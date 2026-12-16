using Blog.Web.Data;
using Blog.Web.Models.Domain;
using Blog.Web.Models.ViewModels;
using Blog.Web.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.Linq;
using Blog.Web.Helpers;
namespace Blog.Web.Controllers
{
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class AdminTagsController : Controller
    {
        private readonly ITagRepository _tagRepository;
        public AdminTagsController(ITagRepository tagRepository)
        {
            this._tagRepository = tagRepository;
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [ActionName("Add")]
        public async Task<IActionResult> Add(AddTagRequest addTagRequest)
        {
            if (!ModelState.IsValid)
            {
                return View(addTagRequest);
            }

            var tag = new Tag
            {
                Name = addTagRequest.Name,
                DisplayName = addTagRequest.DisplayName
            };

            await _tagRepository.AddAsync(tag);

            return RedirectToAction("List");
        }

        [HttpGet]
        [ActionName("List")]
        public async Task<IActionResult> List(
            string? searchQuery,
            int page = 1,
            string sortColumn = "Name",
            string sortDir = "asc")
        {
            page = Math.Max(1, page);

            ViewBag.SearchQuery = searchQuery;
            ViewBag.SortColumn = sortColumn;
            ViewBag.SortDir = sortDir;

            var tagsQuery = _tagRepository.GetQueryable(searchQuery);

            tagsQuery = tagsQuery.ApplySorting(sortColumn, sortDir);

            var paginatedTags = await PaginatedList<Tag>.CreateAsync(
                tagsQuery,
                page,
                5);

            return View(paginatedTags);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var tag = await _tagRepository.GetAsync(id);

            if (tag != null)
            {
                var editTagRequest = new EditTagRequest
                {
                    Id = tag.Id,
                    Name = tag.Name,
                    DisplayName = tag.DisplayName
                };

                return View(editTagRequest);
            }
            return View(null);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(EditTagRequest editTagRequest)
        {
            if (!ModelState.IsValid)
            {
                return View(editTagRequest);
            }

            var tag = new Tag
            {
                Id = editTagRequest.Id,
                Name = editTagRequest.Name,
                DisplayName = editTagRequest.DisplayName
            };

            var updatedTag = await _tagRepository.UpdateAsync(tag);

            if (updatedTag == null)
            {
                ModelState.AddModelError("", "Unable to update tag.");
                return View(editTagRequest);
            }

            return RedirectToAction("List");
        }


        [HttpPost]
        public async Task<IActionResult> Delete(EditTagRequest editTagRequest)
        {
            var deletedTag = await _tagRepository.DeleteAsync(editTagRequest.Id);
            return RedirectToAction("List");
        }

    }
}
