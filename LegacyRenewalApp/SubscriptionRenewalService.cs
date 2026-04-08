using System;
using System.Collections.Generic;

namespace LegacyRenewalApp
{
    public class SubscriptionRenewalService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly ISubscriptionPlanRepository _planRepository;
        private readonly IEnumerable<IDiscountStrategy> _discountStrategies;
        private readonly IEnumerable<ISupportFeeStrategy> _supportFeeStrategies;
        private readonly IEnumerable<IPaymentFeeStrategy> _paymentFeeStrategies;
        private readonly IEnumerable<ITaxRateStrategy> _taxRateStrategies;
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IInvoiceNotifier _invoiceNotifier;

        public SubscriptionRenewalService() : this(
            new CustomerRepository(),
            new SubscriptionPlanRepository(),
            new IDiscountStrategy[]
            {
                new SilverDiscount(),
                new GoldDiscount(),
                new PlatinumDiscount(),
                new EducationDiscount(),
                new LongTermDiscount(),
                new BasicLoyaltyDiscount(),
                new SmallTeamDiscount(),
                new MediumTeamDiscount(),
                new LargeTeamDiscount(),
                new LoyaltyPointsDiscount()
            },
            new ISupportFeeStrategy[]
            {
                new StartSupportFee(),
                new ProSupportFee(),
                new EnterpriseSupportFee()
            },
            new IPaymentFeeStrategy[]
            {
                new CardPaymentFee(),
                new BankTransferPaymentFee(),
                new PayPalPaymentFee(),
                new InvoicePaymentFee()
            },
            new ITaxRateStrategy[]
            {
                new PolandTaxRate(),
                new GermanyTaxRate(),
                new CzechRepublicTaxRate(),
                new NorwayTaxRate()
            },
            new LegacyInvoiceRepository(),
            new LegacyInvoiceNotifier())
        {
        }

        public SubscriptionRenewalService(
            ICustomerRepository customerRepository,
            ISubscriptionPlanRepository planRepository,
            IEnumerable<IDiscountStrategy> discountStrategies,
            IEnumerable<ISupportFeeStrategy> supportFeeStrategies,
            IEnumerable<IPaymentFeeStrategy> paymentFeeStrategies,
            IEnumerable<ITaxRateStrategy> taxRateStrategies,
            IInvoiceRepository invoiceRepository,
            IInvoiceNotifier invoiceNotifier)
        {
            _customerRepository = customerRepository;
            _planRepository = planRepository;
            _discountStrategies = discountStrategies;
            _supportFeeStrategies = supportFeeStrategies;
            _paymentFeeStrategies = paymentFeeStrategies;
            _taxRateStrategies = taxRateStrategies;
            _invoiceRepository = invoiceRepository;
            _invoiceNotifier = invoiceNotifier;
        }

        public RenewalInvoice CreateRenewalInvoice(
            int customerId, string planCode, int seatCount,
            string paymentMethod, bool includePremiumSupport, bool useLoyaltyPoints)
        {
            if (customerId <= 0) throw new ArgumentException("Customer id must be positive");
            if (string.IsNullOrWhiteSpace(planCode)) throw new ArgumentException("Plan code is required");
            if (seatCount <= 0) throw new ArgumentException("Seat count must be positive");
            if (string.IsNullOrWhiteSpace(paymentMethod)) throw new ArgumentException("Payment method is required");

            string normalizedPlanCode = planCode.Trim().ToUpperInvariant();
            string normalizedPaymentMethod = paymentMethod.Trim().ToUpperInvariant();

            var customer = _customerRepository.GetById(customerId);
            var plan = _planRepository.GetByCode(normalizedPlanCode);

            if (!customer.IsActive)
                throw new InvalidOperationException("Inactive customers cannot renew subscriptions");

            decimal baseAmount = (plan.MonthlyPricePerSeat * seatCount * 12m) + plan.SetupFee;
            decimal discountAmount = 0m;
            string notes = string.Empty;

            foreach (var strategy in _discountStrategies)
            {
                if (strategy.AppliesTo(customer, plan, seatCount))
                {
                    var (amount, note) = strategy.Calculate(baseAmount, customer, plan, seatCount);
                    discountAmount += amount;
                    notes += note;
                }
            }

            decimal subtotalAfterDiscount = baseAmount - discountAmount;
            if (subtotalAfterDiscount < 300m)
            {
                subtotalAfterDiscount = 300m;
                notes += "minimum discounted subtotal applied; ";
            }

            decimal supportFee = 0m;
            if (includePremiumSupport)
            {
                foreach (var strategy in _supportFeeStrategies)
                {
                    if (strategy.AppliesTo(normalizedPlanCode))
                    {
                        var (amount, note) = strategy.Calculate();
                        supportFee = amount;
                        notes += note;
                        break;
                    }
                }
            }

            decimal paymentFee = 0m;
            foreach (var strategy in _paymentFeeStrategies)
            {
                if (strategy.AppliesTo(normalizedPaymentMethod))
                {
                    var (amount, note) = strategy.Calculate(subtotalAfterDiscount + supportFee);
                    paymentFee = amount;
                    notes += note;
                    break;
                }
            }

            decimal taxRate = 0.20m;
            foreach (var strategy in _taxRateStrategies)
            {
                if (strategy.AppliesTo(customer.Country))
                {
                    taxRate = strategy.Calculate();
                    break;
                }
            }

            decimal taxBase = subtotalAfterDiscount + supportFee + paymentFee;
            decimal taxAmount = taxBase * taxRate;
            decimal finalAmount = taxBase + taxAmount;

            if (finalAmount < 500m)
            {
                finalAmount = 500m;
                notes += "minimum invoice amount applied; ";
            }

            var invoice = new RenewalInvoice
            {
                InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{customerId}-{normalizedPlanCode}",
                CustomerName = customer.FullName,
                PlanCode = normalizedPlanCode,
                PaymentMethod = normalizedPaymentMethod,
                SeatCount = seatCount,
                BaseAmount = Math.Round(baseAmount, 2, MidpointRounding.AwayFromZero),
                DiscountAmount = Math.Round(discountAmount, 2, MidpointRounding.AwayFromZero),
                SupportFee = Math.Round(supportFee, 2, MidpointRounding.AwayFromZero),
                PaymentFee = Math.Round(paymentFee, 2, MidpointRounding.AwayFromZero),
                TaxAmount = Math.Round(taxAmount, 2, MidpointRounding.AwayFromZero),
                FinalAmount = Math.Round(finalAmount, 2, MidpointRounding.AwayFromZero),
                Notes = notes.Trim(),
                GeneratedAt = DateTime.UtcNow
            };

            _invoiceRepository.Save(invoice);

            if (!string.IsNullOrWhiteSpace(customer.Email))
            {
                _invoiceNotifier.Notify(
                    customer.Email,
                    "Subscription renewal invoice",
                    $"Hello {customer.FullName}, your renewal for plan {normalizedPlanCode} " +
                    $"has been prepared. Final amount: {invoice.FinalAmount:F2}.");
            }

            return invoice;
        }
    }
}