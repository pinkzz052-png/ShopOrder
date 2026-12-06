using System;
using System.Collections.Generic;
using System.Text;

namespace ShopOrder.BLL.CustomException
{
    public class NotFoundException(string message) : Exception(message);
    public class BusinessRuleException(string message) : Exception(message);
    public class UpdateFailedException(string message) : Exception(message);
}
