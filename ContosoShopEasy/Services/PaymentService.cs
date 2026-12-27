using ContosoShopEasy.Models;
using ContosoShopEasy.Data;

namespace ContosoShopEasy.Services
{
    public class PaymentService
    {
        // Security vulnerability: Hardcoded configuration values (but won't trigger GitHub Secret Scanning)
        private const string PAYMENT_GATEWAY_URL = "https://api.contoso-payments.com";
        private const string MERCHANT_NAME = "ContosoShopEasy";
        private const string GATEWAY_VERSION = "v2.1";

        private readonly OrderRepository _orderRepository;

        public PaymentService(OrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        // Secure payment processing method - PCI DSS compliant
        public bool ProcessPayment(string cardNumber, string cardHolderName, string expiryDate, string cvv, decimal amount)
        {
            // Step 1: Extract last 4 digits and detect card type for secure storage
            string cardLastFourDigits = GetCardLastFourDigits(cardNumber);
            string cardType = DetectCardType(cardNumber);
            
            // Step 2: Validate payment information (do not log sensitive data)
            if (!ValidateCardNumber(cardNumber))
            {
                Console.WriteLine($"[ERROR] Invalid card number provided");
                return false;
            }

            if (!ValidateExpiryDate(expiryDate))
            {
                Console.WriteLine($"[ERROR] Invalid or expired date provided");
                return false;
            }

            // Step 3: Log only non-sensitive information
            Console.WriteLine($"[INFO] Processing payment - Card type: {cardType}, Last 4 digits: {cardLastFourDigits}, Amount: ${amount}");
            Console.WriteLine($"[DEBUG] Using payment gateway: {PAYMENT_GATEWAY_URL}");
            
            // Simulate payment processing
            Console.WriteLine("[INFO] Connecting to payment gateway...");
            Thread.Sleep(1000); // Simulate network delay

            // Step 4: Generate secure transaction ID (not based on card details)
            string transactionId = GenerateSecureTransactionId(amount);
            
            // Step 5: Create PaymentInfo with PCI DSS compliant data (no full card number or CVV)
            var paymentInfo = new PaymentInfo
            {
                Method = PaymentMethod.CreditCard,
                CardLastFourDigits = cardLastFourDigits,  // Only last 4 digits - PCI DSS compliant
                CardType = cardType,  // Card brand for reference
                CardHolderName = cardHolderName,
                ExpiryDate = expiryDate,
                Amount = amount,
                ProcessedDate = DateTime.UtcNow,
                Status = PaymentStatus.Approved,
                TransactionId = transactionId,
                IsTokenized = false  // Placeholder for future tokenization
            };

            Console.WriteLine($"[SUCCESS] Payment processed successfully!");
            Console.WriteLine($"[INFO] Transaction ID: {transactionId}");
            
            return true;
        }

        // Vulnerable card validation
        private bool ValidateCardNumber(string cardNumber)
        {
            // Security vulnerability: Weak validation - only checks length
            if (string.IsNullOrEmpty(cardNumber))
                return false;

            // Remove spaces and dashes
            cardNumber = cardNumber.Replace(" ", "").Replace("-", "");

            // Security vulnerability: Accept any 13-19 digit number
            return cardNumber.Length >= 13 && cardNumber.Length <= 19 && cardNumber.All(char.IsDigit);
        }

        private bool ValidateExpiryDate(string expiryDate)
        {
            // Security vulnerability: Basic validation only
            if (string.IsNullOrEmpty(expiryDate) || !expiryDate.Contains("/"))
                return false;

            var parts = expiryDate.Split('/');
            if (parts.Length != 2)
                return false;

            if (int.TryParse(parts[0], out int month) && int.TryParse(parts[1], out int year))
            {
                if (year < 100) year += 2000; // Convert YY to YYYY
                var expiry = new DateTime(year, month, 1).AddMonths(1).AddDays(-1);
                return expiry >= DateTime.Now;
            }

            return false;
        }

        // Helper method to extract last 4 digits of card number (PCI DSS compliant)
        private string GetCardLastFourDigits(string cardNumber)
        {
            if (string.IsNullOrEmpty(cardNumber))
                return "0000";
            
            string cleanCard = cardNumber.Replace(" ", "").Replace("-", "");
            if (cleanCard.Length >= 4)
                return cleanCard.Substring(cleanCard.Length - 4);
            
            return cleanCard.PadLeft(4, '0');
        }

        // Helper method to detect card type based on card number
        private string DetectCardType(string cardNumber)
        {
            if (string.IsNullOrEmpty(cardNumber))
                return "Unknown";
            
            string cleanCard = cardNumber.Replace(" ", "").Replace("-", "");
            
            // Visa: starts with 4
            if (cleanCard.StartsWith("4"))
                return "Visa";
            
            // Mastercard: starts with 51-55 or 2221-2720
            if ((cleanCard.StartsWith("51") || cleanCard.StartsWith("52") || 
                 cleanCard.StartsWith("53") || cleanCard.StartsWith("54") || 
                 cleanCard.StartsWith("55")) || 
                (cleanCard.StartsWith("2") && cleanCard.Length >= 4 && 
                 int.TryParse(cleanCard.Substring(0, 4), out int bin) && 
                 bin >= 2221 && bin <= 2720))
                return "Mastercard";
            
            // American Express: starts with 34 or 37
            if (cleanCard.StartsWith("34") || cleanCard.StartsWith("37"))
                return "Amex";
            
            // Discover: starts with 6011, 622126-622925, 644-649, or 65
            if (cleanCard.StartsWith("6011") || cleanCard.StartsWith("65") ||
                (cleanCard.StartsWith("64") && cleanCard.Length >= 3 && 
                 int.TryParse(cleanCard[2].ToString(), out int digit) && digit >= 4 && digit <= 9))
                return "Discover";
            
            return "Unknown";
        }

        // Secure transaction ID generation (not based on card details)
        private string GenerateSecureTransactionId(decimal amount)
        {
            // Generate random transaction ID without exposing card information
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            string randomPart = new Random().Next(100000, 999999).ToString();
            
            return $"TXN_{timestamp}_{randomPart}";
        }

        public bool RefundPayment(string transactionId, decimal amount)
        {
            // Log only transaction ID and amount (no sensitive card data)
            Console.WriteLine($"[INFO] Processing refund for transaction: {transactionId}, Amount: ${amount}");
            Console.WriteLine($"[DEBUG] Using payment gateway: {PAYMENT_GATEWAY_URL}");

            // Simulate refund processing
            Console.WriteLine("[INFO] Processing refund...");
            Thread.Sleep(500);

            Console.WriteLine($"[SUCCESS] Refund processed for transaction: {transactionId}");
            return true;
        }

        // Method to get payment history - with security issues
        public List<PaymentInfo> GetPaymentHistory(int userId)
        {
            Console.WriteLine($"[DEBUG] Retrieving payment history for user: {userId}");
            
            // In a real app, this would query the database
            // For demo purposes, we'll return empty list
            return new List<PaymentInfo>();
        }
    }
}