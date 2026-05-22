using DreamySweets.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Web.Http;
using System.Web.Http.Description;

namespace DreamySweets.Controllers
{
    public class VouchersController : ApiController
    {
        private DreamySweetsDBEntities db = new DreamySweetsDBEntities();

        // GET: api/Vouchers
        public IQueryable<VoucherModel> GetVouchers()
        {
            return db.Vouchers.Select(v => new VoucherModel
            {
                VoucherId = v.VoucherId,
                VoucherCode = v.VoucherCode,
                DiscountValue = v.DiscountValue,
                IsPercent = v.IsPercent,
                MaxDiscountAmount = v.MaxDiscountAmount,
                MinAmount = v.MinAmount,
                ExpiryDate = v.ExpiryDate,
                IsActive = v.IsActive,
                CreatedAt = v.CreatedAt,
                UpdatedAt = v.UpdatedAt
            });
        }

        // GET: api/Vouchers/5
        [ResponseType(typeof(VoucherModel))]
        public IHttpActionResult GetVoucher(int id)
        {
            Voucher voucher = db.Vouchers.Find(id);
            if (voucher == null)
            {
                return NotFound();
            }

            var model = new VoucherModel
            {
                VoucherId = voucher.VoucherId,
                VoucherCode = voucher.VoucherCode,
                DiscountValue = voucher.DiscountValue,
                IsPercent = voucher.IsPercent,
                MaxDiscountAmount = voucher.MaxDiscountAmount,
                MinAmount = voucher.MinAmount,
                ExpiryDate = voucher.ExpiryDate,
                IsActive = voucher.IsActive,
                CreatedAt = voucher.CreatedAt,
                UpdatedAt = voucher.UpdatedAt
            };

            return Ok(model);
        }

        // PUT: api/Vouchers/5
        [ResponseType(typeof(void))]
        public IHttpActionResult PutVoucher(int id, VoucherModel voucherModel)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Tìm entity gốc từ database
            var voucher = db.Vouchers.Find(id);
            if (voucher == null)
            {
                return NotFound();
            }

            // Map dữ liệu từ Model vào Entity
            voucher.VoucherCode = voucherModel.VoucherCode;
            voucher.DiscountValue = voucherModel.DiscountValue;
            voucher.IsPercent = voucherModel.IsPercent;
            voucher.MaxDiscountAmount = voucherModel.MaxDiscountAmount;
            voucher.MinAmount = voucherModel.MinAmount;
            voucher.ExpiryDate = voucherModel.ExpiryDate;
            voucher.IsActive = voucherModel.IsActive;
            voucher.UpdatedAt = DateTime.Now;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VoucherExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return StatusCode(HttpStatusCode.NoContent);
        }

        // POST: api/Vouchers
        [ResponseType(typeof(VoucherModel))]
        public IHttpActionResult PostVoucher(VoucherModel voucherModel)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var voucher = new Voucher
            {
                VoucherCode = voucherModel.VoucherCode,
                DiscountValue = voucherModel.DiscountValue,
                IsPercent = voucherModel.IsPercent,
                MaxDiscountAmount = voucherModel.MaxDiscountAmount,
                MinAmount = voucherModel.MinAmount,
                ExpiryDate = voucherModel.ExpiryDate,
                IsActive = voucherModel.IsActive,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            db.Vouchers.Add(voucher);
            db.SaveChanges();
            voucherModel.VoucherId = voucher.VoucherId;
            voucherModel.CreatedAt = voucher.CreatedAt;
            voucherModel.UpdatedAt = voucher.UpdatedAt;

            return CreatedAtRoute("DefaultApi", new { id = voucher.VoucherId }, voucherModel);
        }

        // DELETE: api/Vouchers/5
        [ResponseType(typeof(VoucherModel))]
        public IHttpActionResult DeleteVoucher(int id)
        {
            Voucher voucher = db.Vouchers.Find(id);
            if (voucher == null)
            {
                return NotFound();
            }

            var model = new VoucherModel
            {
                VoucherId = voucher.VoucherId,
                VoucherCode = voucher.VoucherCode,
                DiscountValue = voucher.DiscountValue,
                IsActive = voucher.IsActive
            };

            db.Vouchers.Remove(voucher);
            db.SaveChanges();

            return Ok(model);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool VoucherExists(int id)
        {
            return db.Vouchers.Count(e => e.VoucherId == id) > 0;
        }
    }
}