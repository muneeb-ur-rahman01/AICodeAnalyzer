using AutoMapper;
using AICodeAnalyzer.Models;
using AICodeAnalyzer.DTOs.Repository;
using AICodeAnalyzer.DTOs.Scan;
using AICodeAnalyzer.DTOs.Report;
using AICodeAnalyzer.DTOs.User;
using AICodeAnalyzer.DTOs.Auth;
using AICodeAnalyzer.DTOs.Security;
using AICodeAnalyzer.DTOs.Code;
using AICodeAnalyzer.DTOs.Dashboard;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AIReviewSystem.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // =========================
            // AUTH
            // =========================

            CreateMap<User, RegisterDto>().ReverseMap();
            CreateMap<User, LoginDto>().ReverseMap();
            CreateMap<User, UserDto>();

            // =========================
            // REPOSITORY
            // =========================

            CreateMap<Repository, CreateRepositoryDto>().ReverseMap();

                CreateMap<Repository, RepositoryDto>()
                    .ForMember(
                        dest => dest.BranchCount,
                                opt => opt.MapFrom(src => src.Branches.Count)
                           );

            CreateMap<RepositoryBranch, RepositoryBranchDto>().ReverseMap();

            // =========================
            // SCAN
            // =========================

            CreateMap<ScanHistory, ScanResultDto>()
                .ForMember(dest => dest.TotalIssues,
                    opt => opt.MapFrom(src => src.ScanResults != null ? src.ScanResults.Count : 0));

            CreateMap<ScanResult, ScanIssueDto>().ReverseMap();

            CreateMap<CodeIssue, CodeIssueDto>().ReverseMap();

            CreateMap<SecurityIssue, SecurityIssueDto>().ReverseMap();

            CreateMap<RefactoringSuggestion, RefactoringSuggestionDto>().ReverseMap();

            // Report
            CreateMap<AIReviewResult, ReportDto>();

            // =========================
            // SECURITY
            // =========================

            CreateMap<SecurityIssue, SecurityIssueDto>();
            CreateMap<Vulnerability, VulnerabilityDto>();

            // =========================
            // DASHBOARD
            // =========================

            CreateMap<DashboardStats, DashboardDto>()
                .ForMember(dest => dest.TotalRepositories,
                    opt => opt.MapFrom(src => src.TotalRepositories))
                .ForMember(dest => dest.TotalScans,
                    opt => opt.MapFrom(src => src.TotalScans))
                .ForMember(dest => dest.TotalIssues,
                    opt => opt.MapFrom(src => src.TotalIssues))
                .ForMember(dest => dest.CriticalIssues,
                    opt => opt.MapFrom(src => src.CriticalIssues));

            // =========================
            // FLATTENING
            // =========================

            CreateMap<ScanHistory, ScanSummaryDto>()
                .ForMember(dest => dest.RepositoryName,
                    opt => opt.MapFrom(src => src.Repository.Name))
                .ForMember(dest => dest.ScanDate,
                    opt => opt.MapFrom(src => src.CreatedAt));
        }
    }
}