using ExamSystemDAL.Models.enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemDAL.Models.IdentityModule
{
    public class Appuser:IdentityUser
    {
        public int AppId {  get; set; }

        public Roles AppRole { get; set;}


    }
}
