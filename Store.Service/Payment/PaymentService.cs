using AutoMapper;
using Microsoft.Extensions.Configuration;
using Store.Domain.Contracts;
using Store.Domain.Entities.Orders;
using Store.Domain.Entities.Products;
using Store.Domain.Exceptions.NotFound;
using Store.Domain.Exceptions.NotFound.BasketExceptions;
using Store.Domain.Exceptions.NotFound.ProductExceptions;
using Store.Persistence.Repository;
using Store.Service.Abstractions.Payment;
using Store.Shared.DTOs.Baskets;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Product = Store.Domain.Entities.Products.Product;

namespace Store.Service.Payment
{
    public class PaymentService(
        IBasketRepository _basketRepository,
        IUnitOfWork _unitOfWork,
        IConfiguration _configuration,
        IMapper _mapper) : IPaymentService
    {
        public async Task<BasketItemDto> CreatePaymentIntentAsync(string BasketId)
        {
            // Calc Amount = Subtotal + Delivery method Cost 
            var GetBasketById = await _basketRepository.GetBasketAsync(BasketId) 
                ?? throw new BasketNotFoundException(BasketId);


                // check if amount Updated or not based on Price
            foreach(var item in GetBasketById.Items)
            {
                // Get product by item id  
                var Product = await _unitOfWork.GetRepository<int, Product>().GetAsync(item.Id)?? 
                    throw new ProductNotFoundException(item.Id);
                // Update  Price
                item.Price =  Product.Price;
            }

            // Get SubTotal 
            var subTotal = GetBasketById.Items.Sum(x => x.Price * x.Quantity);

            // Get Delivery Method Cost 
            var delivery = await _unitOfWork.GetRepository<int, DeliveryMethod>().GetAsync(GetBasketById.DeliveryMethodId.Value)??
                throw new Exception($"There is not Delivery with Id: {GetBasketById.DeliveryMethodId.Value} ");

            GetBasketById.ShippingCost = delivery.Price;
            var amount = subTotal + delivery.Price;
            //Send Amount To Stripe
            StripeConfiguration.ApiKey = _configuration["StripeOptions:SecretKey"];
            // For Transactions
            PaymentIntentService paymentIntentService = new PaymentIntentService();
            PaymentIntent paymentIntent; // For Assigned

            if(GetBasketById.PaymentIntentId is null)
            {
                var Option = new PaymentIntentCreateOptions()
                {
                    Amount = (long)amount * 100,
                    Currency = "usd",
                    PaymentMethodTypes = new List<string>() { "Visa", "Master", "E-Card" }
                };
              paymentIntent =   await paymentIntentService.CreateAsync(Option);
            }
            else
            {
                var Option = new PaymentIntentUpdateOptions()
                {
                    Amount = (long)amount * 100,
                };
                paymentIntent =   await  paymentIntentService.UpdateAsync(GetBasketById.PaymentIntentId,Option);
            }
            GetBasketById.PaymentIntentId = paymentIntent.Id;
            GetBasketById.ClientSecret = paymentIntent.ClientSecret;

          GetBasketById = await  _basketRepository.UpdateBasketAsync(GetBasketById, TimeSpan.FromDays(1));
            return _mapper.Map<BasketItemDto>(GetBasketById);   

        }
    }
}
