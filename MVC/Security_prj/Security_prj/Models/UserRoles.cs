using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using Security_prj.Models;
namespace Security_prj.Models
{
    public class UserRoles : RoleProvider
    {
        public override string ApplicationName { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public override void AddUsersToRoles(string[] usernames, string[] roleNames)
        {
            throw new NotImplementedException();
        }

        public override void CreateRole(string roleName)
        {
            throw new NotImplementedException();
        }

        public override bool DeleteRole(string roleName, bool throwOnPopulatedRole)
        {
            throw new NotImplementedException();
        }

        public override string[] FindUsersInRole(string roleName, string usernameToMatch)
        {
            throw new NotImplementedException();
        }

        public override string[] GetAllRoles()
        {
            throw new NotImplementedException();
        }

        public override string[] GetRolesForUser(string username)
        {
           using(MVCSecurityDBEntities context= new MVCSecurityDBEntities())
            {
                var useroles = (from user in context.Users
                                join rolemapping in context.UserRolesMappings
                                on user.U_id equals rolemapping.UserId
                                join role in context.RoleMasters
                                on rolemapping.RoleId equals role.RId
                                where user.UserName == username
                                select role.RoleName).ToArray();
                return useroles;

            }
        }

        public override string[] GetUsersInRole(string roleName)
        {
            throw new NotImplementedException();
        }

        public override bool IsUserInRole(string username, string roleName)
        {
            throw new NotImplementedException();
        }

        public override void RemoveUsersFromRoles(string[] usernames, string[] roleNames)
        {
            throw new NotImplementedException();
        }

        public override bool RoleExists(string roleName)
        {
            throw new NotImplementedException();
        }
    }
}