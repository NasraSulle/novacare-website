using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using NovaCare.Components.Pages.StaffPages;
using NovaCare.Data;
using NovaCare.Interfaces;
using NovaCare.Modals.StaffModals;
using NovaCare.Shared.DTOs;
using NovaCare.Shared.DTOs.StaffDTOs;
using System.Security.Claims;

namespace NovaCare.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<Staff> _userManager;
        private readonly AuthenticationStateProvider _authStateProvider;
        private readonly IDbContextFactory<NovaCareDbContext> _contextFactory;
        public UserService(UserManager<Staff> userManager, AuthenticationStateProvider authStateProvider, IDbContextFactory<NovaCareDbContext> contextFactory, IStaffService staffService)
        {
            _userManager = userManager;
            _authStateProvider = authStateProvider;
            _contextFactory = contextFactory;
        }
        public static async Task SeedDefaultAdmin(IServiceProvider serviceProvider)
        {
            //var dbContext = serviceProvider.GetRequiredService<NovaCareDbContext>();
            //await dbContext.Database.MigrateAsync();

            var userManager = serviceProvider.GetRequiredService<UserManager<Staff>>();
            var staffService = serviceProvider.GetRequiredService<IStaffService>();

            var emplIdCode = await staffService.AddEmployeeIdCodeAsync();

            var adminEmail = "admin@novacare.com";
            var password = "Admin@12345";

            var existingAdmin = await userManager.FindByNameAsync(adminEmail);

            if (existingAdmin == null)
            {
                List<StaffTitle> staffTitlesToAdd = new();

                //var title = new StaffTitle
                //{
                //    //Id = 8,
                //    StaffTitleName = "System Admin",
                //    TitleGroupId = 4, //Administrators
                //    StaffTypeId = 1 //System Administrator
                //};

                //staffTitlesToAdd.Add(title);


                var defaultAdmin = new Staff
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FisrtName = "System",
                    MiddleName = "Super",
                    LastName = "Administrator",
                    EmployeeId = $"EMP{emplIdCode}",
                    RegisteredDate = DateTime.UtcNow,
                    Age = 30,

                    StaffTitles = staffTitlesToAdd,

                    StaffStatusId = 1, //Available

                    IsGetStaffModules = true,
                    IsViewAllPatients = true,
                    IsViewAllDoctors = true,
                    IsViewAllStaffs = true,
                    IsViewAllHelps = true,
                    IsViewAllLeaders = true,
                    IsViewAllMedicines = true,
                    IsViewAllRooms = true,
                    IsViewAllNurses = true,
                    IsViewAllPharmacists = true,
                    IsViewAllLabTechs = true,
                    IsViewAllCashiers = true,
                    IsViewAllAdmins = true,
                    IsViewAllLabTests = true,

                    IsViewLabTestById = true,
                    IsViewPatientById = true,
                    IsViewDoctorById = true,
                    IsViewStaffById = true,
                    IsViewHelpById = true,
                    IsViewLeaderById = true,
                    IsViewMedicineById = true,
                    IsViewRoomById = true,

                    IsCreateNewLabTest = true,
                    IsCreateNewPatient = true,
                    IsCreateNewStaff = true,
                    IsCreateNewMedicine = true,

                    IsUpdateOrEditLabTest = true,
                    IsUpdateOrEditPatient = true,
                    IsUpdateOrEditStaff = true,
                    IsUpdateOrEditMedicine = true,
                    AccessConfigurations = true,
                };

                var result = await userManager.CreateAsync(defaultAdmin, password);

                if (!result.Succeeded)
                {
                    throw new Exception($"Failed to create default admin: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
                else 
                {
                    var userId = await userManager.GetUserIdAsync(defaultAdmin);
                    await staffService.AssignTitleAsync(userId, 8);

                    var employeeId = $"EMP{emplIdCode}";
                    var code = Convert.ToInt32(employeeId.Substring(3));
                    var codeUpdateResult = await staffService.UpdateEmployeeIdCodeAsync(userId, code);
                }
            }
        }

        public async Task<StaffDto> GetLoggedInUserAsync()
        {
            var authState = await _authStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;

            if (user.Identity?.IsAuthenticated == true)
            {
                var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!string.IsNullOrEmpty(userId))
                {
                    using var context = _contextFactory.CreateDbContext();

                    // Project directly into the DTO to let EF Core build the perfect SQL query
                    var currentStaff = await context.Users
                        .AsNoTracking()
                        .Where(x => x.Id == userId)
                        .Select(staff => new StaffDto
                        {
                            Id = staff.Id,
                            FisrtName = staff.FisrtName,
                            MiddleName = staff.MiddleName,
                            LastName = staff.LastName,
                            StaffPhoto = staff.StaffPhoto,
                            Bio = staff.Bio,
                            IsSuspended = staff.IsSuspended,
                            Email = staff.Email == null ? string.Empty : staff.Email,

                            // Clinical Titles (StaffTypeId == 2)
                            ClinicalTitleName = staff.StaffTitles
                                .Where(x => x.StaffTypeId == 2)
                                .Select(x => x.StaffTitleName)
                                .FirstOrDefault() == null
                                    ? string.Empty
                                    : staff.StaffTitles.Where(x => x.StaffTypeId == 2).Select(x => x.StaffTitleName).FirstOrDefault(),

                            ClinicalTitleGroupName = staff.StaffTitles
                                .Where(x => x.StaffTypeId == 2)
                                .Select(x => x.StaffTitleGroup.GroupName)
                                .FirstOrDefault() == null
                                    ? string.Empty
                                    : staff.StaffTitles.Where(x => x.StaffTypeId == 2).Select(x => x.StaffTitleGroup.GroupName).FirstOrDefault(),

                            // Administrative Titles (StaffTypeId == 1)
                            AdministrativeTitleName = staff.StaffTitles
                                .Where(x => x.StaffTypeId == 1)
                                .Select(x => x.StaffTitleName)
                                .FirstOrDefault() == null
                                    ? string.Empty
                                    : staff.StaffTitles.Where(x => x.StaffTypeId == 1).Select(x => x.StaffTitleName).FirstOrDefault(),

                            AdministrativeTitleGroupName = staff.StaffTitles
                                .Where(x => x.StaffTypeId == 1)
                                .Select(x => x.StaffTitleGroup.GroupName)
                                .FirstOrDefault() == null
                                    ? string.Empty
                                    : staff.StaffTitles.Where(x => x.StaffTypeId == 1).Select(x => x.StaffTitleGroup.GroupName).FirstOrDefault(),

                            AdministrativeGroupId = staff.StaffTitles
                                .Where(x => x.StaffTypeId == 1)
                                .Select(x => x.TitleGroupId)
                                .FirstOrDefault(),

                            ClinicalGroupId = staff.StaffTitles
                                .Where(x => x.StaffTypeId == 2)
                                .Select(x => x.TitleGroupId)
                                .FirstOrDefault(),

                            // for permissions
                            IsGetStaffModules = staff.IsGetStaffModules,
                            IsViewAllAdmins = staff.IsViewAllAdmins,
                            IsViewAllNurses = staff.IsViewAllNurses,
                            IsViewAllPatients = staff.IsViewAllPatients,
                            IsViewAllDoctors = staff.IsViewAllDoctors,
                            IsViewAllStaffs = staff.IsViewAllStaffs,
                            IsViewAllHelps = staff.IsViewAllHelps,
                            IsViewAllLeaders = staff.IsViewAllLeaders,
                            IsViewAllPharmacists = staff.IsViewAllPharmacists,
                            IsViewAllLabTechs = staff.IsViewAllLabTechs,
                            IsViewAllCashiers = staff.IsViewAllCashiers,
                            IsViewAllMedicines = staff.IsViewAllMedicines,
                            IsViewAllRooms = staff.IsViewAllRooms,
                            IsViewAllLabTests = staff.IsViewAllLabTests,

                            IsViewLabTestById = staff.IsViewLabTestById,
                            IsViewPatientById = staff.IsViewPatientById,
                            IsViewDoctorById = staff.IsViewDoctorById,
                            IsViewStaffById = staff.IsViewStaffById,
                            IsViewHelpById = staff.IsViewHelpById,
                            IsViewLeaderById = staff.IsViewLeaderById,
                            IsViewMedicineById = staff.IsViewMedicineById,
                            IsViewRoomById = staff.IsViewRoomById,

                            CanChooseStaffOfTheWeek = staff.CanChooseStaffOfTheWeek,

                            IsCreateNewLabTest = staff.IsCreateNewLabTest,
                            IsCreateNewPatient = staff.IsCreateNewPatient,
                            IsCreateNewStaff = staff.IsCreateNewStaff,
                            IsCreateNewMedicine = staff.IsCreateNewMedicine,

                            IsUpdateOrEditLabTest = staff.IsUpdateOrEditLabTest,
                            IsUpdateOrEditPatient = staff.IsUpdateOrEditPatient,
                            IsUpdateOrEditStaff = staff.IsUpdateOrEditStaff,
                            AccessConfigurations = staff.AccessConfigurations,
                            IsUpdateOrEditMedicine = staff.IsUpdateOrEditMedicine
                        })
                        .FirstOrDefaultAsync();

                    if (currentStaff != null)
                    {
                        return currentStaff;
                    }
                }
            }

            // Fallback if not authenticated or not found in database
            return new StaffDto();
        }


        public async Task<string> FindStaffValidEmailAddressAsync(string email)
        {
            var staff = await _userManager.FindByEmailAsync(email);
            if (staff == null)
            {
                return string.Empty;
            }


            return staff.Email ?? string.Empty;
        }

        public async Task<string> SendNewPasswordAsync(string email)
        {
            var staff = await _userManager.FindByEmailAsync(email);
            if (staff == null)
            {
                return string.Empty;
            }

            string newPasswordToReturn = string.Empty;
            string randomStringPart = Guid.NewGuid().ToString().Substring(0, 4);
            Random rand = new Random();
            string randomNumberPart = rand.Next(100, 1000).ToString();
            string newPassword = $"PSW@{randomStringPart}_{randomNumberPart}";

            var token = await _userManager.GeneratePasswordResetTokenAsync(staff);
            var result = await _userManager.ResetPasswordAsync(staff, token, newPassword);

            if (result.Succeeded)
                newPasswordToReturn = newPassword;

            return newPasswordToReturn;
        }
    }
}
