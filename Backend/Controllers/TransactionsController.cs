using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrabajoFinalProgramacion3.Data;
using TrabajoFinalProgramacion3.DTOs;
using TrabajoFinalProgramacion3.Models;

namespace TrabajoFinalProgramacion3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public TransactionsController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult Create(CreateTransactionDTO transactionDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var transaction = new Transaction
            {
                CryptoCode = transactionDTO.CryptoCode,
                Action = transactionDTO.Action,
                CryptoAmount = transactionDTO.CryptoAmount,
                DateTime = transactionDTO.DateTime,
                Money = 1000
            };

            _context.Transactions.Add(transaction);
            _context.SaveChanges();

            return Ok();
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var transactions = _context.Transactions.ToList();
            return Ok(transactions);
        }
    }
}
