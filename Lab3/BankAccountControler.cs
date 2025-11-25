using BankAccount.tests;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Lab3
{
    [ApiController]
    [Route("api/[controller]")]

    public class BankAccountController : ControllerBase
    {
        private readonly BankAccount.tests.BankAccount _account;

        
        public BankAccountController(BankAccount.tests.BankAccount account)
        {
            _account = account;
        }

        [HttpPost("replenish")]
        public IActionResult Replenish([FromBody] decimal amount)
        {
            _account.Replenish(new Money(amount, _account.Balance.Currency));
            return Ok(new { balance = _account.Balance.Amount, currency = _account.Balance.Currency.ToString() });
        }

        [HttpPost("withdraw")]
        public IActionResult Withdraw([FromBody] decimal amount)
        {
            try
            {
                _account.Withdraw(new Money(amount, _account.Balance.Currency));
                return Ok(new { balance = _account.Balance.Amount, currency = _account.Balance.Currency.ToString() });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("accrual")]
        public IActionResult InterestAccrual([FromBody] decimal interestRate)
        {
            try
            {
                _account.InterestAccrual(interestRate);
                return Ok(new { balance = _account.Balance.Amount, currency = _account.Balance.Currency.ToString() });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("balance")]
        public IActionResult GetBalance()
        {
            return Ok(new { balance = _account.Balance.Amount, currency = _account.Balance.Currency.ToString() });
        }

    }





}
