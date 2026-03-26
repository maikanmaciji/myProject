using Microsoft.AspNetCore.Mvc;
using myProject.Data;
using Microsoft.EntityFrameworkCore;
using myProject.Models;

namespace myProject.Controllers
{
    public class ItemsController : Controller
    {
        private readonly Context _context;
        public ItemsController(Context context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _context.Items.ToListAsync();
            return View(items);
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create([Bind("Id,Name,Price,Quantity")] Item item)
        {
            if (ModelState.IsValid)
            {
                _context.Add(item);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(item);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            //var item = await _context.Items.FirstOrDefault(x=>x.Id == id);
            var item = await _context.Items.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return View(item);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Price,Quantity")] Item item)
        {
            if (ModelState.IsValid)
            {
            
                _context.Update(item);
                await _context.SaveChangesAsync();
               
                return RedirectToAction("Index");   
            }           
            return View(item);
        }   

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var item = await _context.Items.FirstOrDefaultAsync(x => x.Id == id);
            if (item == null)
            {
                return NotFound();
            }
            return View(item);
        }
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if(item != null)
            {
                _context.Items.Remove(item);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return NotFound();
            
        }



        /*public IActionResult OverView()
        {
            var Item = new Item()
            {
                Id = 1,
                Name = "Keyboard",
                Price = 10.99m,
                Quantity = 5
            };
            return View(Item);
        }

        public IActionResult Edit(int id)
        {

            return Content("Id = " + id);
        }*/
    }
}