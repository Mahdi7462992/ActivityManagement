using ActivityManagement.Frameworks.ResponseFrameworks.Contracts;
using ActivityManagement.Frameworks.ResponseFrameworks;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System;
using ActivityManagement.Models.Services.Contracts;
using ActivityManagement.Models.DomainModels;
using ActivityManagement.Frameworks;

namespace ActivityManagement.Models.Services.Repositories
{
    public class DailyRepository : IDailyRepository
    {
        private readonly ActivityManagementDbContext _context;

        public DailyRepository(ActivityManagementDbContext context)
        {
            _context = context;
        }

        #region [- DeleteAsync(Daily obj) -]

        public async Task<IResponse<Daily>> DeleteAsync(Daily obj)
        {
            try
            {
                var existingDaily = await _context.Daily.FindAsync(obj.Id);
                if (existingDaily == null)
                {
                    return new Response<Daily>(false, HttpStatusCode.NotFound, ResponseMessages.NullInput, null);
                }

                _context.Entry(existingDaily).State = EntityState.Detached;
                _context.Daily.Remove(existingDaily);
                await SaveChanges();
                return new Response<Daily>(true, HttpStatusCode.OK, ResponseMessages.SuccessfullOperation, obj);
            }
            catch (Exception)
            {

                return new Response<Daily>(false, HttpStatusCode.InternalServerError, ResponseMessages.Error, null);
            }
        }

        #endregion

        #region [- InsertAsync(Daily obj) -]

        public async Task<IResponse<Daily>> InsertAsync(Daily obj)
        {
            try
            {
                if (obj == null)
                {
                    return new Response<Daily>(false, HttpStatusCode.UnprocessableContent, ResponseMessages.NullInput, null);
                }
                _context.Daily.AddAsync(obj);
                await SaveChanges();
                return new Response<Daily>(true, HttpStatusCode.OK, ResponseMessages.SuccessfullOperation, obj);
            }
            catch (Exception)
            {

                return new Response<Daily>(false, HttpStatusCode.InternalServerError, ResponseMessages.Error, null);
            }
        }

        #endregion

        #region [- SaveChanges() -]

        public async Task SaveChanges()
        {
            await _context.SaveChangesAsync();
        }

        #endregion

        #region [- Select() -]
        public async Task<IResponse<Daily>> Select(Daily Daily)
        {
            try
            {
                var responseValue = new Daily();
                responseValue = await _context.Daily.FindAsync(Daily.Id);
                return responseValue is null ?
                     new Response<Daily>(false, HttpStatusCode.UnprocessableContent, ResponseMessages.NullInput, null) :
                     new Response<Daily>(true, HttpStatusCode.OK, ResponseMessages.SuccessfullOperation, responseValue);
            }
            catch (Exception)
            {
                return new Response<Daily>(false, HttpStatusCode.InternalServerError, ResponseMessages.Error, null);
            }
        }
        #endregion

        #region [- SelectAll() -]

        public async Task<IResponse<IEnumerable<Daily>>> SelectAll()
        {
            try
            {
                var Dailys = await _context.Daily.AsNoTracking().ToListAsync();
                return Dailys is null ?
                    new Response<IEnumerable<Daily>>(false, HttpStatusCode.UnprocessableContent, ResponseMessages.NullInput, null) :
                    new Response<IEnumerable<Daily>>(true, HttpStatusCode.OK, ResponseMessages.SuccessfullOperation, Dailys);
            }
            catch (Exception)
            {
                return new Response<IEnumerable<Daily>>(false, HttpStatusCode.InternalServerError, ResponseMessages.Error, null);
            }
        }

        #endregion

        #region [- UpdateAsync(Daily obj) -]

        public async Task<IResponse<Daily>> UpdateAsync(Daily obj)
        {
            try
            {
                if (obj is null)
                {
                    return new Response<Daily>(false, HttpStatusCode.UnprocessableContent, ResponseMessages.NullInput, null);
                }
                _context.Daily.Attach(obj);
                _context.Entry(obj).State = EntityState.Modified;
                await SaveChanges();
                return new Response<Daily>(true, HttpStatusCode.OK, ResponseMessages.SuccessfullOperation, obj);
            }
            catch (Exception)
            {
                return new Response<Daily>(false, HttpStatusCode.InternalServerError, ResponseMessages.Error, null);
            }
        }

        #endregion
    }
}
