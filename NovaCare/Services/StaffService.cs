using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.NativeInterop;
using NovaCare.Data;
using NovaCare.Interfaces;
using NovaCare.Modals.DiseaseModals;
using NovaCare.Modals.DoctorModals;
using NovaCare.Modals.StaffModals;
using NovaCare.Shared.DTOs;
using NovaCare.Shared.DTOs.ReportDTOs;
using NovaCare.Shared.DTOs.RoomDTOs;
using NovaCare.Shared.DTOs.StaffDTOs;
using System.Text.RegularExpressions;
using static MudBlazor.Icons.Material;

namespace NovaCare.Services
{
    public class StaffService : IStaffService
    {
        private readonly IDbContextFactory<NovaCareDbContext> _contextFactory;
        public StaffService(IDbContextFactory<NovaCareDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<int> AddEmployeeIdCodeAsync()
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();

                var emplIdCode = new EmployeeId();

                var result = context.EmployeeIds.Add(emplIdCode);
                await context.SaveChangesAsync();

                return result.Entity.EmployeeIdCode;
            }
            catch
            {
                return 0;
            }
        }

        public async Task<bool> AddStaffDepartmentAsync(StaffTypeDto typeDto)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();

                if (typeDto == null) return false;

                var newStaffType = new StaffType
                {
                    StaffTypeName = typeDto.StaffTypeName,
                    StaffTypeCode = typeDto.StaffTypeCode
                };

                var result = context.StaffTypes.Add(newStaffType);
                await context.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> AddStaffTitleAsync(StaffTitleDto titleDto)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();

                if (titleDto == null) return false;

                var newStaffTitle = new StaffTitle
                {
                    StaffTitleName = titleDto.StaffTitleName,
                    TitleGroupId = titleDto.TitleGroupId,
                    StaffTypeId = titleDto.StaffTypeId
                };

                var result = context.StaffTitles.Add(newStaffTitle);
                await context.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> AddStaffTitleGroupAsync(StaffTitleGroupDto groupDto)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();

                if (groupDto == null) return false;

                var newStaffTitle = new StaffTitleGroup
                {
                    GroupName = groupDto.GroupName,
                    RegisteredDate = groupDto.RegisteredDate
                };

                var result = context.StaffTitleGroups.Add(newStaffTitle);
                await context.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> AwardStaffOfTheWeekAsync(string staffId)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();

                await context.Staffs
                            .Where(x => x.IsStaffOfTTheWeek)
                            .ExecuteUpdateAsync(setter => setter.SetProperty(x => x.IsStaffOfTTheWeek, false));

                await context.Staffs
                    .Where(x => x.Id == staffId)
                    .ExecuteUpdateAsync(setter => setter.SetProperty(x => x.IsStaffOfTTheWeek, true));

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<StaffDto>> GetAllStaffsAsync()
        {
            using var context = _contextFactory.CreateDbContext();
            var staffs = await context.Staffs
                .AsNoTracking()
                .Select(staff => new StaffDto
                {
                    Id = staff.Id,
                    FisrtName = staff.FisrtName,
                    MiddleName = staff.MiddleName,
                    LastName = staff.LastName,
                    IsSuspended = staff.IsSuspended,
                    StaffPhoto = staff.StaffPhoto,
                    Bio = staff.Bio,
                    Email = staff.Email ?? string.Empty,
                    EmployeeId = staff.EmployeeId ?? string.Empty,
                    ClinicalTitleName = staff.StaffTitles!.Where(x => x.StaffTypeId == 2).Select(x => x.StaffTitleName).FirstOrDefault() ?? string.Empty,
                    AdministrativeTitleName = staff.StaffTitles!.Where(x => x.StaffTypeId == 1).Select(x => x.StaffTitleName).FirstOrDefault() ?? string.Empty,
                    StaffStatusName = staff.StaffStatus!.StaffStatusName,
                    AdministrativeGroupId = staff.StaffTitles!.Where(x => x.StaffTypeId == 1).Select(x => x.TitleGroupId).FirstOrDefault(),
                    AdministrativeTitleGroupName = staff.StaffTitles!.Where(x => x.StaffTypeId == 1).Select(x => x.StaffTitleGroup!.GroupName).FirstOrDefault() ?? string.Empty,
                    ClinicalGroupId = staff.StaffTitles!.Where(x => x.StaffTypeId == 2).Select(x => x.TitleGroupId).FirstOrDefault(),
                    ClinicalTitleGroupName = staff.StaffTitles!.Where(x => x.StaffTypeId == 2).Select(x => x.StaffTitleGroup!.GroupName).FirstOrDefault() ?? string.Empty,
                    RegisteredDate = staff.RegisteredDate,
                    IsStaffOfTTheWeek = staff.IsStaffOfTTheWeek,
                })
                .ToListAsync();

            return staffs;
        }

        public async Task<ReportPreviewDto<StaffDto>> GetAllStaffsAsync(DateTime? fromDate, DateTime? toDate)
        {
            using var context = _contextFactory.CreateDbContext();
            var staffs = await context.Staffs
                .Where(x => x.RegisteredDate >= fromDate && x.RegisteredDate <= toDate)
                .AsNoTracking()
                .Select(staff => new StaffDto
                {
                    Id = staff.Id,
                    FisrtName = staff.FisrtName,
                    MiddleName = staff.MiddleName,
                    LastName = staff.LastName,
                    IsSuspended = staff.IsSuspended,
                    StaffPhoto = staff.StaffPhoto,
                    Email = staff.Email ?? string.Empty,
                    EmployeeId = staff.EmployeeId ?? string.Empty,
                    ClinicalTitleName = staff.StaffTitles!.Where(x => x.StaffTypeId == 2).Select(x => x.StaffTitleName).FirstOrDefault() ?? string.Empty,
                    AdministrativeTitleName = staff.StaffTitles!.Where(x => x.StaffTypeId == 1).Select(x => x.StaffTitleName).FirstOrDefault() ?? string.Empty,
                    StaffStatusName = staff.StaffStatus!.StaffStatusName,
                    AdministrativeGroupId = staff.StaffTitles!.Where(x => x.StaffTypeId == 1).Select(x => x.TitleGroupId).FirstOrDefault(),
                    AdministrativeTitleGroupName = staff.StaffTitles!.Where(x => x.StaffTypeId == 1).Select(x => x.StaffTitleGroup!.GroupName).FirstOrDefault() ?? string.Empty,
                    ClinicalGroupId = staff.StaffTitles!.Where(x => x.StaffTypeId == 2).Select(x => x.TitleGroupId).FirstOrDefault(),
                    ClinicalTitleGroupName = staff.StaffTitles!.Where(x => x.StaffTypeId == 2).Select(x => x.StaffTitleGroup!.GroupName).FirstOrDefault() ?? string.Empty,
                    RegisteredDate = staff.RegisteredDate,
                    IsStaffOfTTheWeek = staff.IsStaffOfTTheWeek,
                })
                .ToListAsync();

            var result = new ReportPreviewDto<StaffDto>
            {
                FromDate = fromDate,
                ToDate = toDate,
                ReportType = "Staff",
                Data = staffs
            };
            return result;
        }

        public async Task<List<StaffTitleGroupDto>> GetAllStaffTitleGroupssAsync()
        {
            using var context = _contextFactory.CreateDbContext();
            var staffGroups = await context.StaffTitleGroups
                .AsNoTracking()
                .Select(group => new StaffTitleGroupDto
                {
                    Id = group.Id,
                    GroupName = group.GroupName,
                    RegisteredDate = group.RegisteredDate,
                    GroupsCount = group.StaffTitles != null ? group.StaffTitles.Count : 0,
                })
                .ToListAsync();

            return staffGroups ?? new();
        }

        public async Task<StaffDto> GetStaffById(string staffId)
        {
            using var context = _contextFactory.CreateDbContext();
            var existingStaff = await context.Staffs.Include(s => s.Schedules)
                .AsNoTracking()
                .Select(staff => new StaffDto
                {
                    Id = staff.Id,
                    FisrtName = staff.FisrtName,
                    MiddleName = staff.MiddleName,
                    LastName = staff.LastName,
                    StaffPhoto = staff.StaffPhoto,
                    Email = staff.Email ?? string.Empty,
                    RegisteredDate = staff.RegisteredDate,
                    Age = staff.Age,
                    EmployeeId = staff.EmployeeId,
                    Gender = staff.Gender,

                    //for permissions
                    IsGetStaffModules = staff.IsGetStaffModules,
                    IsViewAllAdmins = staff.IsViewAllAdmins,
                    IsViewAllNurses = staff.IsViewAllNurses,
                    IsViewAllPatients = staff.IsViewAllPatients,
                    PhoneNumber = staff.PhoneNumber ?? string.Empty,
                    Address = staff.Address ?? string.Empty,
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

                    IsCreateNewLabTest = staff.IsCreateNewLabTest,
                    IsCreateNewPatient = staff.IsCreateNewPatient,
                    IsCreateNewStaff = staff.IsCreateNewStaff,
                    IsCreateNewMedicine = staff.IsCreateNewMedicine,

                    IsUpdateOrEditLabTest = staff.IsUpdateOrEditLabTest,
                    IsUpdateOrEditPatient = staff.IsUpdateOrEditPatient,
                    IsUpdateOrEditStaff = staff.IsUpdateOrEditStaff,
                    IsUpdateOrEditMedicine = staff.IsUpdateOrEditMedicine,
                    CanChooseStaffOfTheWeek = staff.CanChooseStaffOfTheWeek,
                    IsStaffOfTTheWeek = staff.IsStaffOfTTheWeek,

                    ClinicalTitleName = staff.StaffTitles.Where(x => x.StaffTypeId == 2).Select(x => x.StaffTitleName).FirstOrDefault() ?? string.Empty,
                    AdministrativeTitleName = staff.StaffTitles.Where(x => x.StaffTypeId == 1).Select(x => x.StaffTitleName).FirstOrDefault() ?? string.Empty,

                    AdministrativeTitleId = staff.StaffTitles.Where(x => x.StaffTypeId == 1).Select(x => x.Id).FirstOrDefault(),
                    ClinicalTitleId = staff.StaffTitles.Where(x => x.StaffTypeId == 2).Select(x => x.Id).FirstOrDefault(),

                    AdministrativeGroupId = staff.StaffTitles.Where(x => x.StaffTypeId == 1).Select(x => x.TitleGroupId).FirstOrDefault(),
                    ClinicalGroupId = staff.StaffTitles.Where(x => x.StaffTypeId == 2).Select(x => x.TitleGroupId).FirstOrDefault(),


                    StaffStatusName = staff.StaffStatus != null ? staff.StaffStatus.StaffStatusName : string.Empty,
                    StaffStatusId = staff.StaffStatusId,

                    IsSuspended = staff.IsSuspended,
                    Bio = staff.Bio,

                    Schedules = staff.Schedules
                    .OrderBy(s => s.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)s.DayOfWeek)
                    .Select(s => new StaffScheduleDto
                    {
                        Id = s.Id,
                        StaffId = s.StaffId,
                        DayOfWeek = s.DayOfWeek,
                        StartTime = s.StartTime,
                        EndTime = s.EndTime,
                        IsWorkingDay = s.IsWorkingDay,
                        LastUpdatedAt = s.LastUpdatedAt
                    }).ToList()

                })
                .FirstOrDefaultAsync( x => x.Id == staffId);

            return existingStaff ?? new();
        }

        public async Task<bool> GetStaffSuspensionStatus(string staffEmail)
        {
            using var context = _contextFactory.CreateDbContext();
            var existingStaff = await context.Staffs
                .AsNoTracking()
                .Where(x => x.Email.ToLower() == staffEmail.ToLower())
                .Select(staff => new StaffDto
                {
                    IsSuspended = staff.IsSuspended,

                })
                .FirstOrDefaultAsync();

            if(existingStaff != null)
                return existingStaff.IsSuspended;

            return false;
        }

        public async Task<List<StaffStatusDto>> GetStaffStatusAsync()
        {
            using var context = _contextFactory.CreateDbContext();
            var staffStatus = await context.StaffStatuses
                .AsNoTracking()
                .Select(status => new StaffStatusDto
                {
                    Id = status.Id,
                    StaffStatusName = status.StaffStatusName,

                })
                .ToListAsync();

            return staffStatus;
        }

        public async Task AssignTitleAsync(string staffId, int titleId)
        {
            using var context = _contextFactory.CreateDbContext();
            var staff = await context.Users.Include(s => s.StaffTitles).FirstOrDefaultAsync(s => s.Id == staffId);
            var title = await context.StaffTitles.FindAsync(titleId);
            if (staff != null && title != null) { staff.StaffTitles?.Add(title); await context.SaveChangesAsync(); }
        }


        public async Task<StaffTitleDto> GetStaffTitleByIdAsync(int titleId)
        {
            using var context = _contextFactory.CreateDbContext();
            var existingStaff = await context.StaffTitles
                .AsNoTracking()
                .Select(staff => new StaffTitleDto
                {
                    Id = staff.Id,
                    StaffTitleName = staff.StaffTitleName,
                    StaffTypeId = staff.StaffTypeId,
                    TitleGroupId = staff.TitleGroupId,
                    StaffsCount = staff.Staffs != null ? staff.Staffs.Count : 0,
                })
                .FirstOrDefaultAsync(x => x.Id == titleId);

            return existingStaff ?? new();
        }

        public async Task<StaffTitleGroupDto> GetStaffTitleGroupByIdAsync(int groupId)
        {
            using var context = _contextFactory.CreateDbContext();
            var existingStaffGroup = await context.StaffTitleGroups
                .AsNoTracking()
                .Select(group => new StaffTitleGroupDto
                {
                    Id = group.Id,
                    RegisteredDate = group.RegisteredDate,
                    GroupName = group.GroupName,
                    GroupsCount = group.StaffTitles != null ? group.StaffTitles.Count : 0,
                })
                .FirstOrDefaultAsync(x => x.Id == groupId);

            return existingStaffGroup ?? new();
        }

        public async Task<StaffTitleGroupDto> GetStaffTitleGroupIdByNameAsync(string groupName)
        {
            using var context = _contextFactory.CreateDbContext();
            var existingStaffGroup = await context.StaffTitleGroups
                .AsNoTracking()
                .Select(group => new StaffTitleGroupDto
                {
                    Id = group.Id,
                    RegisteredDate = group.RegisteredDate,
                    GroupName = group.GroupName,
                    GroupsCount = group.StaffTitles != null ? group.StaffTitles.Count : 0,
                })
                .FirstOrDefaultAsync(x => x.GroupName == groupName);

            return existingStaffGroup ?? new();
        }

        public async Task<StaffTitleDto> GetStaffTitleIdByNameAsync(string titleName)
        {
            using var context = _contextFactory.CreateDbContext();
            var existingtitle = await context.StaffTitles
                .AsNoTracking()
                .Select(title => new StaffTitleDto
                {
                    Id = title.Id,
                    RegisteredDate = title.RegisteredDate,
                    StaffTitleName = title.StaffTitleName,
                    StaffTypeId = title.StaffTypeId,
                    TitleGroupId = title.TitleGroupId,
                    StaffTypeName = title.StaffType != null ? title.StaffType.StaffTypeName : string.Empty,
                    TitleGroupName = title.StaffTitleGroup != null ? title.StaffTitleGroup.GroupName : string.Empty,
                    StaffsCount = title.Staffs != null ? title.Staffs.Count : 0,
                })
                .FirstOrDefaultAsync(x => x.StaffTitleName == titleName);

            return existingtitle ?? new();
        }

        public async Task<List<StaffTitleDto>> GetStaffTitlesAsync()
        {
            using var context = _contextFactory.CreateDbContext();
            var staffTitles = await context.StaffTitles
                .AsNoTracking()
                .Select(title => new StaffTitleDto
                {
                    Id = title.Id,
                    RegisteredDate = title.RegisteredDate,
                    StaffTitleName = title.StaffTitleName,
                    StaffTypeId = title.StaffTypeId,
                    TitleGroupId = title.TitleGroupId,
                    StaffTypeName = title.StaffType != null ? title.StaffType.StaffTypeName : string.Empty,
                    TitleGroupName = title.StaffTitleGroup != null ? title.StaffTitleGroup.GroupName : string.Empty,
                    StaffsCount = title.Staffs != null ? title.Staffs.Count : 0,

                })
                .ToListAsync();

            return staffTitles;
         }

        public async Task<StaffTypeDto> GetStaffTypeByIdAsync(int typeId)
        {
            using var context = _contextFactory.CreateDbContext();
            var existingType = await context.StaffTypes
                .AsNoTracking()
                .Select(type => new StaffTypeDto
                {
                    Id = type.Id,
                    StaffTypeCode = type.StaffTypeCode,
                    StaffTypeName = type.StaffTypeName,
                    StaffsTitleCount = type.StaffTitles != null ? type.StaffTitles.Count : 0,
                })
                .FirstOrDefaultAsync(x => x.Id == typeId);

            return existingType ?? new();
        }

        public async Task<StaffTypeDto> GetStaffTypeIdByNameAsync(string deptName)
        {
            using var context = _contextFactory.CreateDbContext();
            var existingType = await context.StaffTypes
                .AsNoTracking()
                .Select(group => new StaffTypeDto
                {
                    Id = group.Id,
                    RegisteredDate = group.RegisteredDate,
                    StaffTypeName = group.StaffTypeName,
                    StaffsTitleCount = group.StaffTitles != null ? group.StaffTitles.Count : 0,
                })
                .FirstOrDefaultAsync(x => x.StaffTypeName == deptName);

            return existingType ?? new();
        }

        public async Task<List<StaffTypeDto>> GetStaffTypesAsync()
        {
            using var context = _contextFactory.CreateDbContext();
            var staffTypes = await context.StaffTypes
                .AsNoTracking()
                .Select(title => new StaffTypeDto
                {
                    Id = title.Id,
                    StaffTypeName = title.StaffTypeName,
                    StaffsTitleCount = title.StaffTitles != null ? title.StaffTitles.Count : 0,

                })
                .ToListAsync();

            return staffTypes;
        }

        public async Task<bool> UpdateEmployeeIdCodeAsync(string staffId, int code)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();

                var existingEmpId = await context.EmployeeIds.FirstOrDefaultAsync(x => x.EmployeeIdCode == code);

                if (existingEmpId != null)
                {
                    existingEmpId.StaffId = staffId;

                    context.EmployeeIds.Update(existingEmpId);
                    await context.SaveChangesAsync();
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateStaffAsync(StaffDto staff, string staffId)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();

                var existingStaff = await context.Staffs.FirstOrDefaultAsync(x => x.Id == staffId);

                if (existingStaff != null)
                {
                    existingStaff.FisrtName = staff.FisrtName;
                    existingStaff.MiddleName = staff.MiddleName;
                    existingStaff.LastName = staff.LastName;
                    existingStaff.StaffPhoto = staff.StaffPhoto;
                    existingStaff.Age = staff.Age;
                    existingStaff.EmployeeId = staff.EmployeeId;
                    existingStaff.Address = staff.Address;
                    existingStaff.PhoneNumber = staff.PhoneNumber;
                    existingStaff.Email = staff.Email;
                    existingStaff.Gender = staff.Gender;

                    existingStaff.IsGetStaffModules = staff.IsGetStaffModules;
                    existingStaff.IsViewAllPatients = staff.IsViewAllPatients;

                    existingStaff.IsViewAllDoctors = staff.IsViewAllDoctors;
                    existingStaff.IsViewAllStaffs = staff.IsViewAllStaffs;
                    existingStaff.IsViewAllHelps = staff.IsViewAllHelps;
                    existingStaff.IsViewAllLeaders = staff.IsViewAllLeaders;
                    existingStaff.IsViewAllMedicines = staff.IsViewAllMedicines;
                    existingStaff.IsViewAllRooms = staff.IsViewAllRooms;
                    existingStaff.IsViewAllNurses = staff.IsViewAllNurses;
                    existingStaff.IsViewAllPharmacists = staff.IsViewAllPharmacists;
                    existingStaff.IsViewAllLabTechs = staff.IsViewAllLabTechs;
                    existingStaff.IsViewAllCashiers = staff.IsViewAllCashiers;
                    existingStaff.IsViewAllAdmins = staff.IsViewAllAdmins;
                    existingStaff.IsViewAllLabTests = staff.IsViewAllLabTests;

                    existingStaff.IsViewLabTestById = staff.IsViewLabTestById;
                    existingStaff.IsViewPatientById = staff.IsViewPatientById;
                    existingStaff.IsViewDoctorById = staff.IsViewDoctorById;
                    existingStaff.IsViewStaffById = staff.IsViewStaffById;
                    existingStaff.IsViewHelpById = staff.IsViewHelpById;
                    existingStaff.IsViewLeaderById = staff.IsViewLeaderById;
                    existingStaff.IsViewMedicineById = staff.IsViewMedicineById;
                    existingStaff.IsViewRoomById = staff.IsViewRoomById;

                    existingStaff.IsCreateNewLabTest = staff.IsCreateNewLabTest;
                    existingStaff.IsCreateNewPatient = staff.IsCreateNewPatient;
                    existingStaff.IsCreateNewStaff = staff.IsCreateNewStaff;
                    existingStaff.IsCreateNewMedicine = staff.IsCreateNewMedicine;

                    existingStaff.IsUpdateOrEditLabTest = staff.IsUpdateOrEditLabTest;
                    existingStaff.IsUpdateOrEditPatient = staff.IsUpdateOrEditPatient;
                    existingStaff.IsUpdateOrEditStaff = staff.IsUpdateOrEditStaff;
                    existingStaff.IsUpdateOrEditMedicine = staff.IsUpdateOrEditMedicine;


                    existingStaff.StaffStatusId = staff.StaffStatusId;
                    existingStaff.IsSuspended = staff.IsSuspended;
                    existingStaff.Bio = staff.Bio;

                    foreach (var extitle in existingStaff.StaffTitles ?? new())
                    {
                        extitle.StaffTitleName = staff.StaffTitles?.FirstOrDefault(t => t.Id == extitle.Id)?.StaffTitleName ?? string.Empty;
                        extitle.StaffTypeId = staff.StaffTitles?.FirstOrDefault(t => t.Id == extitle.Id)?.StaffTypeId ?? 0;
                        extitle.TitleGroupId = staff.StaffTitles?.FirstOrDefault(t => t.Id == extitle.Id)?.TitleGroupId ?? 0;
                    }

                    context.Staffs.Update(existingStaff);
                    await context.SaveChangesAsync();
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateStaffDepartmentAsync(StaffTypeDto staffType, int deptId)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();

                var existingDept = await context.StaffTypes.FirstOrDefaultAsync(x => x.Id == deptId);

                if (existingDept != null)
                {
                    existingDept.StaffTypeCode = staffType.StaffTypeCode;
                    existingDept.StaffTypeName = staffType.StaffTypeName;

                    context.StaffTypes.Update(existingDept);
                    await context.SaveChangesAsync();
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateStaffTitleAsync(StaffTitleDto staffTitle, int titled)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();

                var existingTitle = await context.StaffTitles.FirstOrDefaultAsync(x => x.Id == titled);

                if (existingTitle != null)
                {
                    existingTitle.StaffTitleName = staffTitle.StaffTitleName;
                    existingTitle.StaffTypeId = staffTitle.StaffTypeId;
                    existingTitle.TitleGroupId = staffTitle.TitleGroupId;

                    context.StaffTitles.Update(existingTitle);
                    await context.SaveChangesAsync();
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateTitleGroupAsync(StaffTitleGroupDto staffGroup, int groupId)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();

                var existingGroup = await context.StaffTitleGroups.FirstOrDefaultAsync(x => x.Id == groupId);

                if (existingGroup != null)
                {
                    existingGroup.GroupName = staffGroup.GroupName;

                    context.StaffTitleGroups.Update(existingGroup);
                    await context.SaveChangesAsync();
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<StaffScheduleDto>> GetWeeklyScheduleAsync(string staffId)
        {
                using var context = _contextFactory.CreateDbContext();

            if (string.IsNullOrWhiteSpace(staffId))
                return new List<StaffScheduleDto>();

            var existingSchedules = await context.StaffSchedules
                .Where(s => s.StaffId == staffId)
                .ToListAsync();

            // Order Monday (1) -> Saturday (6) -> Sunday (0 treated as 7)
            var orderedDays = Enum.GetValues<DayOfWeek>()
                .OrderBy(d => d == DayOfWeek.Sunday ? 7 : (int)d);

            var result = new List<StaffScheduleDto>();

            foreach (var day in orderedDays)
            {
                var existing = existingSchedules.FirstOrDefault(s => s.DayOfWeek == day);

                if (existing != null)
                {
                    result.Add(new StaffScheduleDto
                    {
                        Id = existing.Id,
                        StaffId = existing.StaffId,
                        DayOfWeek = existing.DayOfWeek,
                        StartTime = existing.StartTime,
                        EndTime = existing.EndTime,
                        IsWorkingDay = existing.IsWorkingDay,
                        LastUpdatedAt = existing.LastUpdatedAt
                    });
                }
                else
                {
                    // Return unconfigured placeholder row so the Edit UI always shows all 7 days
                    result.Add(new StaffScheduleDto
                    {
                        Id = 0,
                        StaffId = staffId,
                        DayOfWeek = day,
                        StartTime = new TimeSpan(8, 0, 0),  // Default 8:00 AM
                        EndTime = new TimeSpan(16, 0, 0),   // Default 4:00 PM
                        IsWorkingDay = day != DayOfWeek.Sunday // Off on Sunday by default
                    });
                }
            }

            return result;
        }

        public async Task<(bool Success, string Message)> SaveWeeklyScheduleAsync(SaveWeeklyScheduleDto request)
        {
            if (string.IsNullOrWhiteSpace(request.StaffId))
                return (false, "Invalid Staff ID.");

            if (request.Schedules == null || !request.Schedules.Any())
                return (false, "No schedule data provided.");

            // 1. Validate time ranges before touching the database
            foreach (var item in request.Schedules)
            {
                if (item.IsWorkingDay)
                {
                    if (!item.StartTime.HasValue || !item.EndTime.HasValue)
                        return (false, $"Please specify both Start and End times for {item.DayName}.");

                    if (item.EndTime.Value <= item.StartTime.Value)
                        return (false, $"End time must be after Start time on {item.DayName}.");
                }
            }

            // 2. Fetch existing DB records for this staff member
                using var context = _contextFactory.CreateDbContext();
            var existingRecords = await context.StaffSchedules

                .Where(s => s.StaffId == request.StaffId)
                .ToListAsync();

            var now = DateTime.UtcNow;

            // 3. Upsert (Update existing or Insert new)
            foreach (var dto in request.Schedules)
            {
                var dbRecord = existingRecords.FirstOrDefault(r => r.DayOfWeek == dto.DayOfWeek);

                if (dbRecord != null)
                {
                    // UPDATE existing row
                    dbRecord.IsWorkingDay = dto.IsWorkingDay;
                    dbRecord.StartTime = dto.IsWorkingDay ? dto.StartTime : null;
                    dbRecord.EndTime = dto.IsWorkingDay ? dto.EndTime : null;
                    dbRecord.UpdatedByStaffId = request.UpdatedByStaffId;
                    dbRecord.LastUpdatedAt = now;
                }
                else
                {
                    // ADD new row
                    context.StaffSchedules.Add(new StaffSchedule
                    {
                        StaffId = request.StaffId,
                        DayOfWeek = dto.DayOfWeek,
                        IsWorkingDay = dto.IsWorkingDay,
                        StartTime = dto.IsWorkingDay ? dto.StartTime : null,
                        EndTime = dto.IsWorkingDay ? dto.EndTime : null,
                        UpdatedByStaffId = request.UpdatedByStaffId,
                        LastUpdatedAt = now
                    });
                }
            }

            await context.SaveChangesAsync();
            return (true, "Weekly schedule updated successfully.");
        }

        public async Task SeedDefaultScheduleAsync(string staffId, string? createdByStaffId = null)
        {
            if (string.IsNullOrWhiteSpace(staffId)) return;
            using var context = _contextFactory.CreateDbContext();

            var hasSchedule = await context.StaffSchedules.AnyAsync(s => s.StaffId == staffId);
            if (hasSchedule) return;

            var defaultDays = Enum.GetValues<DayOfWeek>().Select(day => new StaffSchedule
            {
                StaffId = staffId,
                DayOfWeek = day,
                IsWorkingDay = day != DayOfWeek.Sunday,
                StartTime = day != DayOfWeek.Sunday ? new TimeSpan(8, 0, 0) : null,
                EndTime = day != DayOfWeek.Sunday ? new TimeSpan(16, 0, 0) : null,
                UpdatedByStaffId = createdByStaffId,
                LastUpdatedAt = DateTime.UtcNow
            });

            context.StaffSchedules.AddRange(defaultDays);
            await context.SaveChangesAsync();
        }

    }
}
