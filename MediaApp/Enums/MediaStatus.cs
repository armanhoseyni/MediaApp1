using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaApp.Domain.Enums
{
    public enum MediaStatus
    {
        Pending = 0,    // just uploaded, waiting for admin
        Approved = 1,   // admin approved it
        Rejected = 2    // admin rejected it
    }
}
