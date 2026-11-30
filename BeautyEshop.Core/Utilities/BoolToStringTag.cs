using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public static class BoolToStringTag
{

    public static string ToStr(this bool param)
    {
        return param ? "بله" : "خیر";
    }

}

