using ContosoShopEasy.Models;
using ContosoShopEasy.Data;

namespace ContosoShopEasy.Services
{
    public class ProductService
    {
        private readonly ProductRepository _productRepository;

        public ProductService(ProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public List<Product> GetAllProducts()
        {
            return _productRepository.GetAllProducts();
        }

        public Product? GetProductById(int id)
        {
            return _productRepository.GetProductById(id);
        }

        public List<Product> GetProductsByCategory(int categoryId)
        {
            return _productRepository.GetProductsByCategory(categoryId);
        }

        // Secure search method - implements proper input validation
        public List<Product> SearchProducts(string searchTerm)
        {
            // Step 1: Validate input length to prevent DoS attacks
            if (string.IsNullOrEmpty(searchTerm) || searchTerm.Length > 255)
            {
                Console.WriteLine("[INFO] Search query validation failed - invalid length");
                return new List<Product>();
            }

            // Step 2: Sanitize input - only allow alphanumeric characters, spaces, and safe punctuation
            string sanitizedTerm = SanitizeSearchInput(searchTerm);
            
            if (string.IsNullOrEmpty(sanitizedTerm))
            {
                Console.WriteLine("[WARNING] Search term rejected - contains invalid characters");
                return new List<Product>();
            }

            // Step 3: Log safe information only (no actual search terms in logs)
            Console.WriteLine($"[INFO] Executing secure search (term length: {sanitizedTerm.Length})");
            
            // Step 4: Pass sanitized input to repository
            return _productRepository.SearchProducts(sanitizedTerm);
        }

        // Helper method to sanitize search input - allows only safe characters
        private string SanitizeSearchInput(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            // Remove dangerous characters that could be used for SQL injection
            // Only allow: alphanumeric, spaces, hyphens, and ampersands
            var allowedChars = new System.Collections.Generic.HashSet<char>
            {
                ' ', '-', '&', '.', '(', ')'
            };

            var sanitized = new System.Text.StringBuilder();
            foreach (char c in input)
            {
                if (char.IsLetterOrDigit(c) || allowedChars.Contains(c))
                {
                    sanitized.Append(c);
                }
            }

            return sanitized.ToString().Trim();
        }

        public List<Product> GetTopRatedProducts(int count = 10)
        {
            return _productRepository.GetAllProducts()
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.Rating)
                .Take(count)
                .ToList();
        }

        public List<Product> GetFeaturedProducts(int count = 5)
        {
            return _productRepository.GetAllProducts()
                .Where(p => p.IsActive && p.StockQuantity > 0)
                .OrderByDescending(p => p.ReviewCount)
                .Take(count)
                .ToList();
        }

        public bool IsProductInStock(int productId, int quantity = 1)
        {
            var product = _productRepository.GetProductById(productId);
            return product != null && product.StockQuantity >= quantity;
        }

        public bool UpdateStock(int productId, int quantityChange)
        {
            var product = _productRepository.GetProductById(productId);
            if (product != null)
            {
                product.StockQuantity += quantityChange;
                product.LastModified = DateTime.UtcNow;
                return true;
            }
            return false;
        }
    }
}