using AutoMapper;
using Store.Domain.Contracts;
using Store.Domain.Entities.Baskets;
using Store.Domain.Entities.Orders;
using Store.Domain.Entities.Products;
using Store.Domain.Exceptions.NotFound.BasketExceptions;
using Store.Domain.Exceptions.NotFound.ProductExceptions;
using Store.Persistence.Repository;
using Store.Service.Abstractions.Orders;
using Store.Service.Specifications.Orders;
using Store.Service.Specifications.Products;
using Store.Shared.DTOs.Orders;
using Store.Shared.DTOs.Orders.DeliveryMethod;
namespace Store.Service.Orders
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IBasketRepository _basketRepository;

        public OrderService(IUnitOfWork unitOfWork, IMapper mapper, IBasketRepository basketRepository)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _basketRepository = basketRepository ?? throw new ArgumentNullException(nameof(basketRepository));
        }

        public async Task<OrderResponse> CreateOrderAsync(OrderRequest request, string userEmail)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (string.IsNullOrWhiteSpace(userEmail)) throw new ArgumentException("User email is required ", nameof(userEmail));

            try
            {
                var orderAddress = _mapper.Map<OrderAddresses>(request.ShipToAddress);

                var deliveryMethod = await _unitOfWork.GetRepository<int, DeliveryMethod>().GetAsync(request.DeliveryMethodId)
                    ?? throw new Exception($"Delivery method {request.DeliveryMethodId} not found.");

                var basket = await _basketRepository.GetBasketAsync(request.BasketId)
                    ?? throw new BasketNotFoundException(request.BasketId);

                var items = new List<OrderItem>();
                foreach (var item in basket.Items ?? Enumerable.Empty<BasketItem>())
                {
                    var product = await _unitOfWork
                        .GetRepository<int, Product>()
                        .GetAsync(new ProductWithBrandAndTypeSpecification(item.ProductId))
                        ?? throw new ProductNotFoundException(item.ProductId);

                    CheckProductEqualItems(item, product);

                    var productItemOrdered = new ProductItemOrdered(item.ProductId, item.ProductName, item.PictureUrl);
                    var orderItem = new OrderItem(productItemOrdered, item.Price, item.Quantity);
                    items.Add(orderItem);
                }

                var subTotal = items.Sum(x => x.Price * x.Quantity);

                var GetPaymentIntent = new OrderWithPaymentIntentSpecification(basket.PaymentIntentId);

                var getExistOrder = await _unitOfWork.GetRepository<int, Order>().GetAsync(GetPaymentIntent);

                if (getExistOrder is not null)  _unitOfWork.GetRepository<int, Order>().DeleteAsync(getExistOrder);


                var order = new Order(userEmail, orderAddress, deliveryMethod, subTotal, items, basket.PaymentIntentId);

                await _unitOfWork.GetRepository<int, Order>().AddAsync(order);
                if (await _unitOfWork.SaveAsync() <= 0) throw new Exception("Failed to save order.");

                return _mapper.Map<OrderResponse>(order);
            }
            catch (Exception)
            {
                // rethrow to preserve original stack trace for easier diagnosis
                throw;
            }
        }

        private static void CheckProductEqualItems(BasketItem item, Product product)
        {
            if (product == null) return;
            if (product.Price != item.Price) item.Price = product.Price;
            if (product.Name != item.ProductName) item.ProductName = product.Name;
            if (product.PictureUrl != item.PictureUrl) item.PictureUrl = product.PictureUrl;
        }

        public async Task<IEnumerable<DeliveryMethodResponse>> GetDeliveryMethodsAsync()
        {
            var data = await _unitOfWork.GetRepository<int, DeliveryMethod>().GetAllAsync();
            return _mapper.Map<IEnumerable<DeliveryMethodResponse>>(data);
        }

        public async Task<OrderResponse> GetOrderByIdAsync(int id, string userEmail)
        {
            var spec = new OrderSpecification(userEmail, id);
            var order = await _unitOfWork.GetRepository<int, Order>().GetAsync(spec)
                ?? throw new Exception($"Order {id} not found for user {userEmail}.");
            return _mapper.Map<OrderResponse>(order);
        }

        public async Task<IEnumerable<OrderResponse>> GetOrdersForUserAsync(string userEmail)
        {
            var spec = new OrderSpecification(userEmail);
            var orders = await _unitOfWork.GetRepository<int, Order>().GetAllAsync(spec);
            return _mapper.Map<IEnumerable<OrderResponse>>(orders);
        }
    }
}
