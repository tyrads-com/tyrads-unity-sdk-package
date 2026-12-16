using System.Threading.Tasks;
using UnityEngine;

namespace TyrAds.Internal.Infrastructure.Services.ImageProviders
{
    internal interface IImageProvider : IService
    {
        Task<Texture2D> LoadImageAsync(string url);
    }
}
