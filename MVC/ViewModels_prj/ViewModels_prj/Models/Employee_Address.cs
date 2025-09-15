using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ViewModels_prj.Models
{
    public class Employee_Address
    {
        
        public Employee employee { get; set; }
        public Address address { get; set; }

        public string PageTitle { get; set; }


    }
}