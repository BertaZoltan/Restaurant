using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.DataAccess.Models
{
    public enum OrderStatus
    {
        Submitted,
        Accepted,
        Ready,
        Served,
        Rejected
    }
}
