using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketPriceApi.Application.Abstraction;

public interface IFintachartsAuthService
{
    Task<string> GetAccessTokenAsync();
}
