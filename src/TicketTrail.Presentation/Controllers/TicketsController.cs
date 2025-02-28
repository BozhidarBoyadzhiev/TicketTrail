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
using TicketTrail.Data;
using TicketTrail.Presentation.Extensions;
using TicketTrail.Presentation.Models;
using TicketTrail.Services.AuditLog.Contracts;
using TicketTrail.Services.Common.Models.Pagination;
using TicketTrail.Services.Project.Contracts;
using TicketTrail.Services.Ticket.Contracts;
using Ticket = TicketTrail.Data.Ticket;

namespace TicketTrail.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class TicketsController : Controller
{
    private readonly IProjectService projectService;
    private readonly ITicketService ticketService;
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IAuditLogService auditLogService;

    public TicketsController(
        IProjectService projectService,
        ITicketService ticketService,
        UserManager<ApplicationUser> userManager,
        IAuditLogService auditLogService)
    {
        this.projectService = projectService;
        this.ticketService = ticketService;
        this.auditLogService = auditLogService;
        this.userManager = userManager;
    }

    [Authorize(Roles="Admin")]
    [HttpGet("{projectName}/{incidentName}/tickets")]
    public async Task<IActionResult> Tickets(
        string projectName,
        string incidentName,
        long incidentId,
        long projectId,
        [FromQuery] PaginationModel paginationParams)
    {
        var projectDb = await this.projectService.GetProjectByIdAsync(projectId);
        if (projectDb == null)
        {
            return this.NotFound();
        }

        var pagedResult = await this.ticketService.GetPagedTicketsByProjectIdAsync(
            projectId,
            paginationParams);

        var projectViewModel = projectDb.ToViewModel(pagedResult.Items!);
        projectViewModel.CurrentPage = pagedResult.CurrentPage;
        projectViewModel.TotalPages = pagedResult.TotalPages;
        projectViewModel.ActionName = this.ControllerContext.RouteData.Values["action"]!.ToString();
        projectViewModel.RouteValues = new Dictionary<string, string>
        {
            { "projectName", projectName },
            { "projectId", projectId.ToString() },
        };

        return this.View(projectViewModel);
    }

    [HttpGet("{projectName}/{incidentName}/tickets/view")]
    public async Task<IActionResult> Read(string projectName, long ticketId)
    {
        var ticketDb = await this.ticketService.GetTicketByIdAsync(ticketId);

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
            ProjectName = projectName,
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
            Page = "Read",
        };

        return this.View(ticket);
    }

    [Authorize(Roles="Admin")]
    [HttpGet("{projectName}/{incidentName}/tickets/create")]
    public async Task<IActionResult> Create(string projectName, long projectId)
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
            ProjectId = (int)projectDb!.Id,
            ProjectName = projectName,
            AvailableUsers = userSelectList,
        };

        return this.View(ticket);
    }

    [Authorize(Roles="Admin")]
    [HttpGet("{projectName}/{incidentName}/tickets/update")]
    public async Task<IActionResult> Update(string projectName, long ticketId)
    {
        var ticketDb = await this.ticketService.GetTicketByIdAsync(ticketId);
        if (ticketDb == null)
        {
            return this.NotFound();
        }

        var allUsers = await this.userManager.Users.ToListAsync();

        var model = new TicketViewModel
        {
            Id = (int)ticketDb.Id,
            ProjectId = (int)ticketDb.ProjectId,
            Title = ticketDb.Title,
            Description = ticketDb.Description,
            Status = ticketDb.Status,
            Priority = ticketDb.Priority!,
            DueTo = ticketDb.DueTo,
            ProjectName = projectName,
            AssignedUserEmails = (ticketDb.AssignedUsers?.Select(u => u.Email).ToList() ?? new List<string?>())!,
            ExistingAttachments = ticketDb.Attachments?
                .Select(a => new TicketAttachmentViewModel
                {
                    Id = a.Id,
                    FileName = a.FileName!,
                    FilePath = a.FilePath!,
                    ContentType = a.ContentType!,
                }).ToList(),
            Page = "Update",
        };

        model.AvailableUsers = allUsers.Select(u => new SelectListItem
        {
            Value = u.Email,
            Text = u.Email,
            Selected = model.AssignedUserEmails.Contains(u.Email!),
        }).ToList();

        return this.View(model);
    }

    [HttpGet("uploads/{fileName}")]
    public IActionResult GetUploadedFile(string fileName)
    {
        var filePath = Path.Combine("Uploads", fileName);

        if (!System.IO.File.Exists(filePath))
        {
            return this.NotFound();
        }

        var contentType = this.GetContentType(filePath);
        var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        return this.File(fileStream, contentType);
    }

    [HttpPost("{projectName}/{incidentName}/tickets/create")]
    [Authorize(Roles="Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TicketViewModel viewModel, string projectName, int projectId)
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
            CreatedOn = DateTime.UtcNow,
            ProjectId = projectId,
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

        var getUserEmail = await this.userManager.GetUserAsync(this.User);

        var currentUrl = System.Web.HttpUtility.UrlDecode(this.HttpContext.Request.Path);
        var actionName = this.ControllerContext.ActionDescriptor.ActionName;
        await this.auditLogService.LogActionAsync(
            getUserEmail!.Email!,
            actionName,
            currentUrl,
            ticket.ProjectId.ToString(),
            new
            {
                After = new
                {
                    ticket.Title,
                    ticket.Description,
                    ticket.Status,
                    ticket.Priority,
                    AssignedUsers = ticket.AssignedUsers.Select(u => u.Email),
                },
            });

        this.TempData["TicketMessageText"] = Common.Ticket.CreationOfTicketSuccessMessage;
        this.TempData["TicketMessageVariant"] = "success";

        await this.ticketService.CreateTicketAsync(ticket, viewModel.Attachments);

        return this.RedirectToAction(nameof(this.Tickets), new { projectName, projectId });
    }

    [Authorize(Roles="Admin")]
    [HttpPost("{projectName}/{incidentName}/tickets/update")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(TicketViewModel viewModel, string projectName, long ticketId)
    {
        var email = this.User.FindFirstValue(ClaimTypes.Email);

        var ticket = await this.ticketService.GetTicketByIdAsync(ticketId);
        if (ticket == null)
        {
            return this.NotFound();
        }

        var changes = await this.auditLogService.GetTicketAuditLog(
            ticketId,
            viewModel.Title!,
            viewModel.Description ?? string.Empty,
            viewModel.Status!,
            viewModel.Priority!,
            viewModel.AssignedUserEmails!);

        ticket.Title = viewModel.Title;
        ticket.Description = viewModel.Description ?? string.Empty;
        ticket.Status = viewModel.Status!;
        ticket.Priority = viewModel.Priority!;
        ticket.DueTo = viewModel.DueTo ?? DateTime.MinValue;
        ticket.UpdatedBy = email;
        ticket.UpdatedOn = DateTime.UtcNow;

        var user = await this.userManager.GetUserAsync(this.User);
        var currentUrl = System.Web.HttpUtility.UrlDecode(this.HttpContext.Request.Path);
        var actionName = this.ControllerContext.ActionDescriptor.ActionName;
        await this.auditLogService.LogActionAsync(
            user!.Email!,
            actionName,
            currentUrl,
            viewModel.ProjectId.ToString(),
            changes);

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

        if (viewModel.Page == "Update")
        {
            this.TempData["TicketMessageText"] = Common.Ticket.UpdateOfTicketSuccessMessage;
            this.TempData["TicketMessageVariant"] = "success";
            return this.RedirectToAction(nameof(this.Tickets), new { projectName, ticket!.ProjectId });
        }

        return this.RedirectToAction(nameof(this.Read), new { projectName, ticketId });
    }

    [Authorize(Roles="Admin")]
    [HttpPost("{projectName}/{incidentName}/tickets/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string projectName, long ticketId)
    {
        var ticket = await this.ticketService.GetTicketByIdAsync(ticketId);

        if (!this.ModelState.IsValid)
        {
            return this.RedirectToAction(nameof(this.Tickets), new { projectName, ticket!.ProjectId });
        }

        var user = await this.userManager.GetUserAsync(this.User);

        var currentUrl = System.Web.HttpUtility.UrlDecode(this.HttpContext.Request.Path);
        var actionName = this.ControllerContext.ActionDescriptor.ActionName;
        await this.auditLogService.LogActionAsync(
            user!.Email!,
            actionName,
            currentUrl,
            ticket!.ProjectId.ToString(),
            new { ticket!.Title, ticket.Description, ticket.Status, ticket.Priority });

        this.TempData["TicketMessageText"] = Common.Ticket.DeletionOfTicketSuccessMessage;
        this.TempData["TicketMessageVariant"] = "success";

        await this.ticketService.DeleteTicketAsync(ticketId);

        return this.RedirectToAction(nameof(this.Tickets), new { projectName, ticket!.ProjectId });
    }

    [HttpPost("{projectName}/{incidentName}/tickets/post-comment")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PostAComment(CommentViewModel viewModel, string projectName, long ticketId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.RedirectToAction(nameof(this.Read), new { projectName, ticketId });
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

        var comment = new Comment
        {
            Content = viewModel.Content,
            TicketId = ticketId,
            CreatedBy = user.Email,
            CreatedOn = DateTime.UtcNow,
        };

        await this.ticketService.PostACommentAsync(comment);

        return this.RedirectToAction(nameof(this.Read), new { projectName, ticketId });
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
}