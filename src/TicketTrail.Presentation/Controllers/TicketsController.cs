using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TicketTrail.Data;
using TicketTrail.Presentation.Extensions;
using TicketTrail.Presentation.Filters;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.AuditLog.Contracts;
using TicketTrail.Services.Common.Models.Filtering;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Identity.Constants;
using TicketTrail.Services.Project.Contracts;
using TicketTrail.Services.Ticket.Contracts;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class TicketsController : Controller
{
    private readonly IProjectService projectService;
    private readonly ITicketService ticketService;
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IAuditLogService auditLogService;
    private readonly IConfiguration configuration;

    public TicketsController(
        IProjectService projectService,
        ITicketService ticketService,
        UserManager<ApplicationUser> userManager,
        IAuditLogService auditLogService,
        IConfiguration configuration)
    {
        this.projectService = projectService;
        this.ticketService = ticketService;
        this.auditLogService = auditLogService;
        this.configuration = configuration;
        this.userManager = userManager;
    }

    [Authorize(Roles = "Admin,ProjectManager,QaTester")]
    [Breadcrumb("Tickets")]
    [HttpGet("{projectName}/{incidentName}/tickets")]
    public async Task<IActionResult> Tickets(
        string projectName,
        string incidentName,
        long incidentId,
        long projectId,
        [FromQuery] PaginationModel paginationParams,
        [FromQuery] TicketFilterModel filterModel)
    {
        var projectDb = await this.projectService.GetProjectByIdAsync(projectId);
        if (projectDb == null)
        {
            return this.NotFound();
        }

        var pagedResult = await this.ticketService.GetFilteredTicketsByProjectIdAndIncidentIdAsync(projectId, incidentId, paginationParams, filterModel);

        var paginationViewModel = new PaginationViewModel
        {
            CurrentPage = pagedResult.CurrentPage,
            TotalPages = pagedResult.TotalPages,
            ActionName = this.ControllerContext.RouteData.Values["action"]!.ToString()!,
            RouteValues = new Dictionary<string, string>
            {
                { "projectName", projectName },
                { "projectId", projectId.ToString() },
                { "incidentName", incidentName },
                { "incidentId", incidentId.ToString() },
            },
        };

        foreach (var prop in typeof(TicketFilterModel).GetProperties())
        {
            var value = prop.GetValue(filterModel);
            if (value != null)
            {
                paginationViewModel.RouteValues.Add(prop.Name, value.ToString()!);
            }
        }

        this.ViewBag.IncidentName = incidentName;
        this.ViewBag.IncidentId = incidentId;
        this.ViewBag.ProjectName = projectName;
        this.ViewBag.ProjectId = projectId;
        this.ViewBag.CurrentFilter = filterModel;
        this.ViewBag.PaginationModel = paginationViewModel;

        var projectViewModel = projectDb.ToViewModel(tickets: pagedResult.Items!);

        this.TempData["TicketSourcePage"] = "Tickets";

        return this.View(projectViewModel);
    }

    [Authorize]
    [Breadcrumb("ViewTicket")]
    [HttpGet("{projectName}/{incidentName}/tickets/view")]
    public async Task<IActionResult> Read(string projectName, string incidentName, long ticketId)
    {
        var user = await this.userManager.GetUserAsync(this.User);
        var ticketDb = await this.ticketService.GetTicketByIdAsync(ticketId);

        if (ticketDb == null)
        {
            return this.NotFound();
        }

        var allComments = ticketDb!.Comments
            .OrderByDescending(c => c.CreatedOn)
            .Select(c => new CommentViewModel
            {
                Content = c.Content,
                CreatedBy = c.CreatedBy,
                CreatedOn = c.CreatedOn,
            })
            .ToList();

        var users = await this.userManager.Users.ToListAsync();
        var availableUsers = users.Select(u => new SelectListItem
        {
            Value = u.Email,
            Text = u.Email,
        }).ToList();

        var ticket = new TicketViewModel()
        {
            Id = (int)ticketDb.Id,
            ProjectId = (int)ticketDb.ProjectId,
            Title = ticketDb.Title,
            Description = ticketDb.Description,
            Status = ticketDb.Status,
            Priority = ticketDb.Priority!,
            DueTo = ticketDb.DueTo,
            CreatedOn = ticketDb.CreatedOn,
            CreatedBy = ticketDb.CreatedBy,
            UpdatedOn = ticketDb.UpdatedOn,
            UpdatedBy = ticketDb.UpdatedBy,
            MarkedForReview = ticketDb.MarkForReview,
            ProjectName = projectName,
            IncidentName = incidentName,
            IncidentId = ticketDb.IncidentId,
            Comments = allComments,
            AssignedUserEmails = (ticketDb.AssignedUsers?
                .Select(u => u.Email)
                .ToList() ?? new List<string>()!)!,
            AvailableUsers = availableUsers,
            ExistingAttachments = ticketDb.Attachments?
                .Select(a => new TicketAttachmentViewModel
                {
                    Id = a.Id,
                    FileName = a.FileName!,
                    FilePath = a.FilePath!,
                    ContentType = a.ContentType!,
                }).ToList(),
        };

        this.TempData["TicketSourcePage"] = "Read";

        return await this.CheckUserAccess(ticket, ticketDb, user!);
    }

    [Authorize(Roles = "Admin,ProjectManager,QaTester")]
    [Breadcrumb("CreateTicket")]
    [HttpGet("{projectName}/{incidentName}/tickets/create")]
    public async Task<IActionResult> Create(string projectName, string incidentName, long projectId, long incidentId)
    {
        var projectDb = await this.projectService.GetProjectByIdAsync(projectId);

        var users = await this.userManager.Users.ToListAsync();
        var userSelectList = users.Select(u => new SelectListItem
        {
            Value = u.Email,
            Text = u.Email,
        }).ToList();

        var ticket = new TicketViewModel
        {
            ProjectId = projectId,
            IncidentId = incidentId,
            ProjectName = projectName,
            IncidentName = incidentName,
            AvailableUsers = userSelectList,
        };

        return this.View(ticket);
    }

    [Authorize(Roles = "Admin,ProjectManager,QaTester")]
    [Breadcrumb("UpdateTicket")]
    [Authorize(Policy = DefaultPolicies.AdminPolicy)]
    [HttpGet("{projectName}/{incidentName}/tickets/update")]
    public async Task<IActionResult> Update(string projectName, string incidentName, long ticketId)
    {
        var user = await this.userManager.GetUserAsync(this.User);
        var ticketDb = await this.ticketService.GetTicketByIdAsync(ticketId);
        if (ticketDb == null)
        {
            return this.NotFound();
        }

        var allUsers = await this.userManager.Users.ToListAsync();

        var model = new TicketViewModel
        {
            Id = ticketDb.Id,
            ProjectId = (int)ticketDb.ProjectId,
            Title = ticketDb.Title,
            Description = ticketDb.Description,
            Status = ticketDb.Status,
            Priority = ticketDb.Priority!,
            DueTo = ticketDb.DueTo,
            ProjectName = projectName,
            IncidentName = incidentName,
            AssignedUserEmails = (ticketDb.AssignedUsers?.Select(u => u.Email).ToList() ?? new List<string?>())!,
            ExistingAttachments = ticketDb.Attachments?
                .Select(a => new TicketAttachmentViewModel
                {
                    Id = a.Id,
                    FileName = a.FileName!,
                    FilePath = a.FilePath!,
                    ContentType = a.ContentType!,
                }).ToList(),
        };

        model.AvailableUsers = allUsers.Select(u => new SelectListItem
        {
            Value = u.Email,
            Text = u.Email,
            Selected = model.AssignedUserEmails.Contains(u.Email!),
        }).ToList();

        if (this.TempData.Peek("TicketSourcePage") == null)
        {
            this.TempData["TicketSourcePage"] = "Update";
        }
        else
        {
            this.TempData.Keep("TicketSourcePage");
        }

        return await this.CheckUserAccess(model, ticketDb, user!);
    }

    [HttpGet("uploads/{fileName}")]
    public async Task<IActionResult> GetUploadedFile(string fileName)
    {
        var folder = this.configuration["FileUpload:UploadDirectory"];
        var filePath = Path.Combine(folder!, fileName);

        if (!System.IO.File.Exists(filePath))
        {
            return this.NotFound();
        }

        var contentType = this.GetContentType(filePath);
        var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        return this.File(fileStream, contentType);
    }

    [Authorize(Roles = "Admin,ProjectManager,QaTester")]
    [HttpPost("{projectName}/{incidentName}/tickets/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TicketViewModel viewModel, string projectName, string incidentName, long projectId, long incidentId)
    {
        if (!this.ModelState.IsValid)
        {
            var users = await this.userManager.Users.ToListAsync();
            viewModel.AvailableUsers = users.Select(u => new SelectListItem
            {
                Value = u.Email,
                Text = u.Email,
            }).ToList();
            return this.View(viewModel);
        }

        var email = this.User.FindFirstValue(ClaimTypes.Email);

        var ticket = new Ticket
        {
            Title = viewModel.Title!,
            Description = viewModel.Description,
            Status = viewModel.Status!,
            Priority = viewModel.Priority!,
            DueTo = (DateTime)viewModel.DueTo!,
            CreatedBy = email,
            CreatedOn = DateTime.Now,
            ProjectId = projectId,
            IncidentId = incidentId,
        };

        if (viewModel.AssignedUserEmails != null && viewModel.AssignedUserEmails.Any())
        {
            var assignedUsers = await this.userManager.Users
                .Where(u => viewModel.AssignedUserEmails.Contains(u.Email!))
                .ToListAsync();

            foreach (var user in assignedUsers)
            {
                ticket.AssignedUsers.Add(user);
            }
        }

        await this.auditLogService.RecordCreateAuditLogAsync<Ticket>(this, ticket);

        this.TempData["TicketMessageText"] = Common.Ticket.CreationOfTicketSuccessMessage;
        this.TempData["TicketMessageVariant"] = "success";

        await this.ticketService.CreateTicketAsync(ticket, viewModel.Attachments);

        return this.RedirectToAction(nameof(this.Tickets), new { projectName, incidentName, incidentId, projectId });
    }

    [Authorize(Roles = "Admin,ProjectManager,QaTester")]
    [HttpPost("{projectName}/{incidentName}/tickets/update")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(TicketViewModel viewModel, string projectName, string incidentName, long ticketId)
    {
        var user = await this.userManager.GetUserAsync(this.User);

        var ticket = await this.ticketService.GetTicketByIdAsync(ticketId);
        if (ticket == null)
        {
            return this.NotFound();
        }

        await this.auditLogService.RecordUpdateAuditLogAsync<Ticket, TicketViewModel>(this, viewModel);

        ticket.Title = viewModel.Title;
        ticket.Description = viewModel.Description ?? string.Empty;
        ticket.Status = viewModel.Status!;
        ticket.Priority = viewModel.Priority!;
        ticket.DueTo = viewModel.DueTo ?? DateTime.MinValue;
        ticket.UpdatedBy = user!.Email;
        ticket.UpdatedOn = DateTime.Now;

        var selectedEmails = viewModel.AssignedUserEmails ?? new List<string>();
        ticket.AssignedUsers.Clear();

        foreach (var userEmail in selectedEmails)
        {
            var assignedUser = await this.userManager.FindByEmailAsync(userEmail);
            if (assignedUser != null)
            {
                ticket.AssignedUsers.Add(assignedUser);
            }
        }

        await this.ticketService.UpdateTicketAsync(
            ticket,
            viewModel.Attachments,
            viewModel.AttachmentsToDelete);

        this.TempData.Keep("TicketSourcePage");
        if (this.TempData.ContainsKey("TicketSourcePage"))
        {
            string sourcePage = this.TempData["TicketSourcePage"]!.ToString()!;
            if (sourcePage == "Read")
            {
                this.TempData["TicketSourcePage"] = string.Empty;
                return this.RedirectToAction(nameof(this.Read), new { projectName, incidentName, ticketId });
            }
        }

        this.TempData["TicketSourcePage"] = string.Empty;
        this.TempData["TicketMessageText"] = Common.Ticket.UpdateOfTicketSuccessMessage;
        this.TempData["TicketMessageVariant"] = "success";
        return this.RedirectToAction(nameof(this.Tickets), new { projectName, incidentName, ticket!.IncidentId, ticket!.ProjectId });
    }

    [Authorize]
    [HttpPost("{projectName}/{incidentName}/tickets/mark-for-review")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkForReview(string projectName, string incidentName, long ticketId)
    {
        var ticket = await this.ticketService.GetTicketByIdAsync(ticketId);
        if (ticket == null)
        {
            return this.NotFound();
        }

        var user = await this.userManager.GetUserAsync(this.User);

        await this.ticketService.MarkForReview(user!.Email!, ticketId);

        return this.RedirectToAction(nameof(this.Read), new { projectName, incidentName, ticketId });
    }

    [Authorize(Roles = "Admin,ProjectManager,QaTester")]
    [HttpPost("{projectName}/{incidentName}/tickets/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string projectName, string incidentName, long ticketId)
    {
        var ticket = await this.ticketService.GetTicketByIdAsync(ticketId);

        if (!this.ModelState.IsValid)
        {
            return this.RedirectToAction(nameof(this.Tickets), new { projectName, incidentName, ticket!.IncidentId, ticket!.ProjectId });
        }

        await this.auditLogService.RecordDeleteAuditLogAsync<Ticket>(this, ticketId);

        this.TempData["TicketMessageText"] = Common.Ticket.DeletionOfTicketSuccessMessage;
        this.TempData["TicketMessageVariant"] = "success";

        await this.ticketService.DeleteTicketAsync(ticketId);

        if (this.TempData.ContainsKey("TicketSourcePage"))
        {
            string sourcePage = this.TempData["TicketSourcePage"]!.ToString()!;
            if (sourcePage == "Read")
            {
                this.TempData["TicketSourcePage"] = string.Empty;
                return this.RedirectToAction("Inbox", "Inbox");
            }
        }

        return this.RedirectToAction(nameof(this.Tickets), new { projectName, incidentName, ticket!.IncidentId, ticket!.ProjectId });
    }

    [Authorize(Roles = "Admin,ProjectManager,QaTester")]
    [HttpPost("{projectName}/{incidentName}/tickets/post-comment")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PostAComment(CommentViewModel viewModel, string projectName, string incidentName, long ticketId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.RedirectToAction(nameof(this.Read), new { projectName, incidentName, ticketId });
        }

        var user = await this.userManager.GetUserAsync(this.User);

        var currentUrl = System.Web.HttpUtility.UrlDecode(this.HttpContext.Request.Path);
        var actionName = this.ControllerContext.ActionDescriptor.ActionName;
        await this.auditLogService.LogActionAsync(
            user!.Email!,
            actionName,
            currentUrl,
            ticketId.ToString(),
            new { viewModel.CreatedBy, viewModel.Content, viewModel.TicketId });

        var ticket = await this.ticketService.GetTicketByIdAsync(ticketId);

        var comment = new Comment
        {
            Content = viewModel.Content,
            TicketId = ticketId,
            Ticket = ticket,
            CreatedBy = user.Email,
            CreatedOn = DateTime.Now,
        };

        await this.ticketService.PostACommentAsync(comment);

        return this.RedirectToAction(nameof(this.Read), new { projectName, incidentName, ticketId });
    }

    private string GetContentType(string path)
    {
        var provider = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
        if (!provider.TryGetContentType(path, out var contentType))
        {
            contentType = "application/octet-stream";
        }

        return contentType;
    }

    private async Task<IActionResult> CheckUserAccess(TicketViewModel ticket, Ticket ticketDb, ApplicationUser user)
    {
        bool isAdmin = await this.userManager.IsInRoleAsync(user!, DefaultRoles.Admin);
        bool isAssignedToUser = ticket.AssignedUserEmails!.Contains(user!.Email!);
        bool isAssignedToQaTester = ticketDb.Incident!.AssignedUsers.Contains(user);
        bool isAssignedToProjManager = ticketDb.Project!.AssignedProjMaster.Contains(user);
        bool isUser = await this.userManager.IsInRoleAsync(user, DefaultRoles.User);
        bool isQaTester = await this.userManager.IsInRoleAsync(user, DefaultRoles.QaTester);
        bool isProjManager = await this.userManager.IsInRoleAsync(user, DefaultRoles.ProjectManager);

        if (isAdmin)
        {
            return this.View(ticket);
        }

        if (isUser && isAssignedToUser)
        {
            return this.View(ticket);
        }

        if (isQaTester && isAssignedToQaTester)
        {
            return this.View(ticket);
        }

        if (isProjManager && isAssignedToProjManager)
        {
            return this.View(ticket);
        }

        return this.NotFound();
    }
}