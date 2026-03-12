//using Microsoft.AspNetCore.Identity;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Security.Claims;
//using System.Text;
//using System.Threading.Tasks;

//namespace User.DAL.Services
//{
//	public class ProfileService : IProfileService
//	{
//		private readonly IUserClaimsPrincipalFactory<Core.Entities.User> _userClaimsPrincipalFactory;
//		private readonly UserManager<Core.Entities.User> _userManager;
//		private readonly RoleManager<IdentityRole<int>> _roleManager;

//		public ProfileService(IUserClaimsPrincipalFactory<Core.Entities.User> userClaimsPrincipalFactory,
//			UserManager<Core.Entities.User> userManager,
//			RoleManager<IdentityRole<int>> roleManager)
//		{
//			_userClaimsPrincipalFactory = userClaimsPrincipalFactory;
//			_userManager = userManager;
//			_roleManager = roleManager;
//		}

//		public async Task GetProfileDataAsync(ProfileDataRequestContext context)
//		{
//			string sub = context.Subject.GetSubjectId();
//			var user = await _userManager.FindByIdAsync(sub);

//			var userClaims = await _userClaimsPrincipalFactory.CreateAsync(user);

//			var claims = userClaims.Claims.ToList();

//			claims = claims.Where(x => context.RequestedClaimTypes.Contains(x.Type)).ToList();
//			claims.Add(new Claim(ClaimTypes.Email, user.Email));
//			//claims.Add(new Claim("subscription_active", user.IsActive.ToString().ToLower()));

//			if (_userManager.SupportsUserRole)
//			{
//				var roles = await _userManager.GetRolesAsync(user);

//				claims.AddRange(roles.Select(role => new Claim(JwtClaimTypes.Role, role)));
//			}

//			context.IssuedClaims = claims;
//		}

//		public async Task IsActiveAsync(IsActiveContext context)
//		{
//			string sub = context.Subject.GetSubjectId();
//			var user = await _userManager.FindByIdAsync(sub);

//			context.IsActive = user != null;
//		}
//	}
//}
