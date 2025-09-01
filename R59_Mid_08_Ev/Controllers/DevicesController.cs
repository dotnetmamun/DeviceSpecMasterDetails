using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DeviceSpecMasterDetails.Models;
using DeviceSpecMasterDetails.ViewModels;
using System.Diagnostics;

namespace DeviceSpecMasterDetails.Controllers
{
    public class DevicesController : Controller
    {
        private readonly DeviceDbContext db;
        private readonly IWebHostEnvironment env;
        public DevicesController(DeviceDbContext db, IWebHostEnvironment env) { this.db = db; this.env = env; }
        public IActionResult Index()
        { 
            //Eager loading
            var data = db.Devices.Include(x=> x.Specs).ToList();
            return View(data);
        }
        public IActionResult Create()
        {
            var model = new DeviceInputModel();
            model.Specs.Add(new Spec { });
            ViewBag.Specs = db.CommonSpecs.ToList();
            return View(model);
        }
        [HttpPost]
        public IActionResult Create(DeviceInputModel model, string operation = "")
        {
            // =======================
            // ADD a new Spec row
            // =======================
            if (operation == "add")
            {
                model.Specs.Add(new Spec { });

                // Clear validation for new row
                foreach (var item in ModelState.Values)
                {
                    item.Errors.Clear();
                    item.RawValue = null;
                }

                // Repopulate dropdown
                ViewBag.Specs = db.CommonSpecs.ToList();
                return View(model);
            }

            // =======================
            // REMOVE a Spec row
            // =======================
            if (operation.StartsWith("remove"))
            {
                int index = int.Parse(operation.Substring(operation.IndexOf("_") + 1));
                if (index >= 0 && index < model.Specs.Count)
                    model.Specs.RemoveAt(index);

                foreach (var item in ModelState.Values)
                {
                    item.Errors.Clear();
                    item.RawValue = null;
                }

                // Repopulate dropdown
                ViewBag.Specs = db.CommonSpecs.ToList();
                return View(model);
            }

            // =======================
            // INSERT / Save new Device
            // =======================
            if (operation == "insert")
            {
                if (ModelState.IsValid)
                {
                    // Create Device entity
                    var device = new Device
                    {
                        DeviceName = model.DeviceName,
                        DeviceType = model.DeviceType,
                        Price = model.Price ?? 0,
                        RealeseDate = model.RealeseDate,
                        InStock = model.InStock
                    };

                    // Save picture if uploaded
                    if (model.Picture != null)
                    {
                        string ext = Path.GetExtension(model.Picture.FileName);
                        string fileName = Path.GetFileNameWithoutExtension(Path.GetRandomFileName()) + ext;
                        string filePath = Path.Combine(env.WebRootPath, "Pictures", fileName);

                        using (var fs = new FileStream(filePath, FileMode.Create))
                        {
                            model.Picture.CopyTo(fs);
                        }

                        device.Picture = fileName;
                    }

                    // Add Device to DB
                    db.Devices.Add(device);
                    db.SaveChanges();

                    // Add Specs directly using EF
                    foreach (var spec in model.Specs)
                    {
                        var newSpec = new Spec
                        {
                            SpecName = spec.SpecName,
                            Value = spec.Value,
                            DeviceId = device.DeviceId
                        };
                        db.Specs.Add(newSpec);
                    }

                    db.SaveChanges();

                    return RedirectToAction("Index");
                }
            }

            // =======================
            // Default: return view with dropdown
            // =======================
            ViewBag.Specs = db.CommonSpecs.ToList();
            return View(model);
        }



        public IActionResult Edit(int id)
        {
            var d = db.Devices.FirstOrDefault(x => x.DeviceId == id);
            if (d == null) return NotFound();
            //Explicit loading
            db.Entry(d).Collection(x => x.Specs).Load();
            var data = new DeviceEditModel
            {
                DeviceId = d.DeviceId,
                DeviceName = d.DeviceName,
                DeviceType = d.DeviceType,
                RealeseDate = d.RealeseDate,
                Price    = d.Price,
                InStock = d.InStock
                

            };
            data.Specs = d.Specs.ToList();
            ViewBag.Specs = db.CommonSpecs.ToList();
            ViewBag.CurrentPic = d.Picture;
            return View(data);
        }
        [HttpPost]
        [HttpPost]
        public IActionResult Edit(DeviceEditModel model, string operation)
        {
            // Find the existing device
            var device = db.Devices.Include(d => d.Specs)
                                   .FirstOrDefault(x => x.DeviceId == model.DeviceId);
            if (device == null) return NotFound();

            // =======================
            // ADD a new Spec row
            // =======================
            if (operation == "add")
            {
                model.Specs.Add(new Spec { });

                // Clear validation for new row
                foreach (var item in ModelState.Values)
                {
                    item.Errors.Clear();
                    item.RawValue = null;
                }

                ViewBag.Specs = db.CommonSpecs.ToList();
                ViewBag.CurrentPic = device.Picture;
                return View(model);
            }

            // =======================
            // REMOVE a Spec row
            // =======================
            if (operation.StartsWith("remove"))
            {
                int index = int.Parse(operation.Substring(operation.IndexOf("_") + 1));
                if (index >= 0 && index < model.Specs.Count)
                    model.Specs.RemoveAt(index);

                foreach (var item in ModelState.Values)
                {
                    item.Errors.Clear();
                    item.RawValue = null;
                }

                ViewBag.Specs = db.CommonSpecs.ToList();
                ViewBag.CurrentPic = device.Picture;
                return View(model);
            }

            // =======================
            // UPDATE Device and Specs
            // =======================
            if (operation == "update")
            {
                if (ModelState.IsValid)
                {
                    // Update Device fields
                    device.DeviceName = model.DeviceName;
                    device.DeviceType = model.DeviceType;
                    device.Price = model.Price ?? 0;
                    device.RealeseDate = model.RealeseDate;
                    device.InStock = model.InStock;

                    // Update picture if new uploaded
                    if (model.Picture != null)
                    {
                        string ext = Path.GetExtension(model.Picture.FileName);
                        string fileName = Path.GetFileNameWithoutExtension(Path.GetRandomFileName()) + ext;
                        string filePath = Path.Combine(env.WebRootPath, "Pictures", fileName);

                        using (var fs = new FileStream(filePath, FileMode.Create))
                        {
                            model.Picture.CopyTo(fs);
                        }

                        device.Picture = fileName;
                    }

                    // Remove old specs
                    db.Specs.RemoveRange(device.Specs);

                    // Add new specs
                    foreach (var spec in model.Specs)
                    {
                        var newSpec = new Spec
                        {
                            SpecName = spec.SpecName,
                            Value = spec.Value,
                            DeviceId = device.DeviceId
                        };
                        db.Specs.Add(newSpec);
                    }

                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }

            // =======================
            // Default: return view with dropdown and current picture
            // =======================
            ViewBag.Specs = db.CommonSpecs.ToList();
            ViewBag.CurrentPic = device.Picture;
            return View(model);
        }

        public IActionResult Delete(int id)
        {
            // Find the device
            var device = db.Devices.Include(d => d.Specs)
                                   .FirstOrDefault(d => d.DeviceId == id);

            if (device == null)
                return NotFound();

            // Remove all related specs
            if (device.Specs.Any())
            {
                db.Specs.RemoveRange(device.Specs);
            }

            // Remove the device
            db.Devices.Remove(device);

            // Save changes
            db.SaveChanges();

            return Json(new { success = true });
        }

    }
}
