using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController, Route("api/checkout"), Authorize(Roles = "Admin,Cashier")]
public sealed class CheckoutController(OrderTransactions transactions) : ControllerBase
{
    [HttpPost]
    public Task<IActionResult> Checkout(CheckoutRequestDto request) =>
        transactions.Sell(User, request);

    [HttpDelete("cancel/{orderId:int}"), Authorize(Roles = "Admin")]
    public Task<IActionResult> Cancel(int orderId) =>
        transactions.Cancel(User, orderId, remove: true);
}
