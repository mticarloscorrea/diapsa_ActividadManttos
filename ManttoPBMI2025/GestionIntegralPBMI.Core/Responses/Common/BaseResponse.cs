using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.Responses.Common
{
    public record BaseResponse(bool Ok, string Message = "");
}
