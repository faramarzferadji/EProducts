using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Order.Api.Data;
using Order.Api.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Order.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderBatchFilesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrderBatchFilesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/OrderBatchFiles
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order.Api.Models.Dto.OrderBatchFileDto>>> GetOrderBatchFiles()
        {
            var batchFiles = await _context.OrderBatchFiles.OrderByDescending(b => b.CreatedDate).ToListAsync();
            var dtos = batchFiles.Select(b => new Order.Api.Models.Dto.OrderBatchFileDto
            {
                BatchFileId = b.BatchFileId,
                SerialNumber = b.SerialNumber,
                CreatedDate = b.CreatedDate.ToString("yyyy-MM-dd HH:mm:ss")
            }).ToList();
            return Ok(dtos);
        }

        // GET: api/OrderBatchFiles/{batchFileId}/orders
        [HttpGet("{batchFileId}/orders")]
        public async Task<ActionResult<IEnumerable<Order.Api.Models.Dto.OrderHeaderDto>>> GetOrdersByBatch(int batchFileId)
        {
            // Return only orders with the matching BatchFileId
            var orders = await _context.OrderHeaders
                .Where(o => o.BatchFileId == batchFileId)
                .ToListAsync();

            var dtos = orders.Select(o => new Order.Api.Models.Dto.OrderHeaderDto
            {
                OrderHeaderId = o.OrderHeaderId,
                UserId = o.UserId,
                UserName = o.UserName,
                UserEmail = o.UserEmail,
                OrderStatus = o.OrderStatus,
                PaymentStatus = o.PaymentStatus,
                OrderTotal = o.OrderTotal,
                OrderDate = o.OrderDate
                // ...map other properties as needed
            }).ToList();
            return Ok(dtos);
        }
        //    }).ToList();
        //    return Ok(dtos);
        //}

        // POST: api/OrderBatchFiles
        [HttpPost]
        public async Task<ActionResult<Order.Api.Models.Dto.OrderBatchFileDto>> CreateBatch([FromBody] List<int> orderHeaderIds)
        {
            if (orderHeaderIds == null || !orderHeaderIds.Any())
                return BadRequest("No order IDs provided");

            var datePart = DateTime.UtcNow.ToString("yyyyMMdd");
            var groupIndex = 1; // You can pass this as a parameter if needed
            var count = orderHeaderIds.Count;
            var serialNumber = $"{datePart}{groupIndex:D2}{count:D3}";

            var batchFile = new OrderBatchFile
            {
                SerialNumber = serialNumber,
                CreatedDate = DateTime.UtcNow
            };
            _context.OrderBatchFiles.Add(batchFile);
            await _context.SaveChangesAsync();

            // There is no BatchFileId property on OrderHeader, so skip this assignment.
            // If you need to associate orders with batch files, create a mapping table.

            // Associate selected orders with the new batch
            var orders = await _context.OrderHeaders
                .Where(o => orderHeaderIds.Contains(o.OrderHeaderId))
                .ToListAsync();
            foreach (var order in orders)
            {
                order.BatchFileId = batchFile.BatchFileId;
            }
            await _context.SaveChangesAsync();

            var dto = new Order.Api.Models.Dto.OrderBatchFileDto
            {
                BatchFileId = batchFile.BatchFileId,
                SerialNumber = batchFile.SerialNumber,
                CreatedDate = batchFile.CreatedDate.ToString("yyyy-MM-dd HH:mm:ss")
            };
            return Ok(dto);
        }
    }
}