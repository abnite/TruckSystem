using System;
using System.Collections.Generic;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.PixelFormats;
using BarcodeLib;
using ImageSharpColor = SixLabors.ImageSharp.Color;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TruckSystem.ApplicationClass;
using TruckSystem.Data;
using TruckSystem.Models;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Hosting;
using TruckSystem.ViewModels;
using MimeKit;
using Net.ConnectCode.Barcode;
using QRCoder;
using ZXing.Rendering;
using Color = System.Drawing.Color;
using Image = System.Drawing.Image;

namespace TruckSystem.Controllers
{
    public class PublicController : Controller
    {
        private readonly TruckDbContext db;
        private readonly DataHelper myHelper;
        private readonly IHostingEnvironment _environment;

        public PublicController(IHostingEnvironment environment,TruckDbContext db, DataHelper myHelper)
        {

            this.db = db;
            this.myHelper = myHelper;
            _environment = environment;
        }
        
        
        private byte[] ConvertImageToBytes(Image img)
        {
            using (MemoryStream ms=new MemoryStream())
            {
                img.Save(ms,System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }
        
        public async Task<IActionResult> ViewInterchange(string Id)
        {
            
          //  var dataString = "Name: Abraham, Age: 20";
            
            try
            {
                ViewData["interchnageNo"] = Id;
                string jsonData = "{\"InterchangeNo\": \""+Id+"\"}";

                string containers = "";

                var getInterchange = await db.Interchanges.Where(i => i.InterchangeNo == Id && i.IsDeleted != true)
                    .Include(i => i.TruckEntry).Include(i => i.TruckEntry.Unit).Include(i => i.TruckEntry.TruckRegister)
                    .Include(i => i.TruckEntry.Driver).FirstOrDefaultAsync();
                var getContainers = await db.ContainerAssignments
                    .Where(i => i.TruckEntryId == getInterchange.TruckEntryId).ToListAsync();

                if (getContainers.Count > 0)
                {
                    foreach (var c in getContainers)
                    {
                        containers +=", "+ c.containerNo;
                    }
                }
               
                
                string jsonData2 = "{\"" +
                                   "\"Truck No\": \""+getInterchange.TruckEntry.TruckRegister.TruckNo+"\",\"Driver Name\": \""+getInterchange.TruckEntry.Driver.FirstName+" ("+getInterchange.TruckEntry.Driver.LicenseNo+")\"," +
                                   "\"Driver PhoneNo\": \""+getInterchange.DriverNo+"\",\"Entry date\": \""+getInterchange.TruckEntry.DateArrival.ToShortDateString() +"\",\"Final Date\": \""+getInterchange.FinalDate.Value.ToShortDateString()+"\"," +
                                   "\"From\": \""+getInterchange.TruckEntry.Unit.UnitName+"\",\"Truck Destination\": \""+getInterchange.Destination +"\",\"InterchangeNo\": \""+Id+"\"," +
                                   "\"Containers\": \""+containers+"\",\"Agency\": \""+getInterchange.Agency +"\",\"Date Printer\": \""+getInterchange.DateAdded.Value.ToShortDateString()+"\"}";

                var getContainerInfo = await db.ContainerAssignments
                    .Where(i => i.TruckEntryId == getInterchange.TruckEntryId)
                    .ToListAsync();
                
                Barcode barcode = new Barcode();
              Image img = barcode.Encode(BarcodeLib.TYPE.CODE128, jsonData, Color.Black, Color.White, 600, 100); 
             
                  
              QRCodeGenerator generator = new QRCodeGenerator();
              QRCodeData qrCodeData = generator.CreateQrCode(jsonData2,QRCodeGenerator.ECCLevel.Q); 
              QRCode qrCode = new QRCode(qrCodeData); 
              Bitmap bitmap = qrCode.GetGraphic(15); 
              
              //convert QRCode image to pass to View
              var bitmapBytes = ConvertImageToBytes(bitmap);
              ViewData["ImageQRCode"] = Convert.ToBase64String(bitmapBytes);

              // Convert the barcode image to bytes and pass it to the view
              var data = ConvertImageToBytes(img);
              ViewData["ImageData"] = Convert.ToBase64String(data);
              
           
            }
            catch (Exception e)
            {
                TempData["ErrorMessage"] = "Error: "+e.Message;

            }

            return View("ViewInterchange");
        }
    }
}