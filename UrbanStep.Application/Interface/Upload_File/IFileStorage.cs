using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UrbanStep.Application.Interface.Upload_File
{
    public interface IFileStorage
    {
        Task<string> SaveVariantImageAsync(int variantId, IFormFile file, CancellationToken ct = default);
        Task DeleteAsync(string relativePath, CancellationToken ct = default);
    }
}
