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
using System.Runtime.InteropServices;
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


// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TruckSystem.Controllers
{
    [Authorize(Roles = "Admin, Security,Operation")]
    public class ExitTruckController : Controller
    {
        private readonly TruckDbContext db;
        private readonly DataHelper myHelper;
        private readonly IWebHostEnvironment _environment;

        public ExitTruckController(IWebHostEnvironment environment,TruckDbContext db, DataHelper myHelper)
        {

            this.db = db;
            this.myHelper = myHelper;
            _environment = environment;
        }
        // GET: /<controller>/
        public IActionResult Index()
        {
            ViewBag.Truck = 0;
            return View();
        }

        public IActionResult SearchTruck(ExitTruckViewModel model)
        {
            int getLocation = myHelper.getUserLocation();
            // var checkCon=from s in db.ContainerDetails join a in db.Assignments on s.ContainerID equals a.ContainerID 
            var GetTruckCount = db.TruckRegisters.Where(i => i.TruckNo == model.TruckNo && i.IsDeleted == false).Count();
            if (GetTruckCount>0)
            {
                var GetTruckinfo = db.TruckRegisters.Where(i => i.TruckNo == model.TruckNo && i.IsDeleted == false).FirstOrDefault();
                var TruckCount = db.TruckEntries.Where(i => i.TruckID == GetTruckinfo.TruckID && i.status == false && i.IsDeleted == false && i.UnitID == getLocation).Count();
                var GetTruckId = db.TruckEntries.Where(i => i.TruckID == GetTruckinfo.TruckID && i.status == false && i.IsDeleted == false && i.UnitID == getLocation).Include(i=>i.Unit).FirstOrDefault();


                if (TruckCount > 0)
                {
                    if(GetTruckId.Unit.EntryType=="First Entry")
                    {
                        var getWaitingArea = db.WaitingAreas.Where(i => i.TruckEntryId == GetTruckId.TruckEntryId && i.ExitDate == null).Count();
                        if(getWaitingArea>0)
                        {
                            ViewBag.Truck = 0;
                            TempData["ErrorMessage"] =  " Waiting payment Exit at Half Load area";
                        }
                        else
                        {
                            ViewBag.Truck = GetTruckId.TruckEntryId;
                        }
                    }
                    else
                    {
                        ViewBag.Truck = GetTruckId.TruckEntryId;
                    }
                   
                    return View("index");


                }
                else
                {
                    ViewBag.Truck = 0;
                    TempData["ErrorMessage"] = model.TruckNo + " Truck is not at the Terminal. No Record Found";
                    return View("index");
                }

            }else
            {
                ViewBag.Truck = 0;
                TempData["ErrorMessage"] = model.TruckNo + " Truck is not at the Terminal. No Record Found";
                return View("index");
            }
            
        }

        public IActionResult SearchTruckInterchange(ExitTruckViewModel model)
        {
            int getLocation = myHelper.getUserLocation();
            // var checkCon=from s in db.ContainerDetails join a in db.Assignments on s.ContainerID equals a.ContainerID 
            var GetTruckCount = db.TruckRegisters.Where(i => i.TruckNo == model.TruckNo && i.IsDeleted == false).Count();
            if (GetTruckCount > 0)
            {
                var GetTruckinfo = db.TruckRegisters.Where(i => i.TruckNo == model.TruckNo && i.IsDeleted == false).FirstOrDefault();
                var TruckCount = db.TruckEntries.Where(i => i.TruckID == GetTruckinfo.TruckID && i.status == false && i.IsDeleted == false && i.UnitID == getLocation).Count();
                var GetTruckId = db.TruckEntries.Where(i => i.TruckID == GetTruckinfo.TruckID && i.status == false && i.IsDeleted == false && i.UnitID == getLocation).Include(i => i.Unit).FirstOrDefault();


                if (TruckCount > 0)
                {
                    if (GetTruckId.Unit.EntryType == "First Entry")
                    {
                        var getWaitingArea = db.WaitingAreas.Where(i => i.TruckEntryId == GetTruckId.TruckEntryId && i.ExitDate == null).Count();
                        if (getWaitingArea > 0)
                        {
                            ViewBag.Truck = 0;
                            TempData["ErrorMessage"] = " Waiting payment Exit at Half Load area";
                        }
                        else
                        {
                            ViewBag.Truck = GetTruckId.TruckEntryId;
                        }
                    }
                    else
                    {
                        ViewBag.Truck = GetTruckId.TruckEntryId;
                    }

                    return View("interchange");


                }
                else
                {
                    ViewBag.Truck = 0;
                    TempData["ErrorMessage"] = model.TruckNo + " Truck is not at the Terminal. No Record Found";
                    return View("interchange");
                }

            }
            else
            {
                ViewBag.Truck = 0;
                TempData["ErrorMessage"] = model.TruckNo + " Truck is not at the Terminal. No Record Found";
                return View("interchange");
            }

        }

        public IActionResult ExitTruck (int Id)
        {
            ViewBag.Truck = Id;
            return PartialView("WayBillEntry");
           
        }

        [Authorize(Policy = "ExitTruckPolicy")]
        [HttpPost]
        public async Task<IActionResult> TruckExit(int Id, ExitTruck Model)
        {
            var GetTruckId = db.TruckEntries.Where(i => i.TruckEntryId == Model.TruckEntryId).FirstOrDefault();
            var GetContainerId = db.ContainerAssignments.Where(i => i.TruckEntryId == Model.TruckEntryId).ToList();
            var getAssignCont = db.ContainerAssignments.Where(i => i.TruckEntryId == Model.TruckEntryId && i.TruckEntry.status == false).Count();
            foreach (var ConId in GetContainerId)
            {
               // var GetContainerInfo = db.ContainerDetails.Where(i => i.ContainerID == ConId.ContainerID).FirstOrDefault();
             //   GetContainerInfo.status = true;
            }
            Model.CreatedBy = myHelper.GetLoggedInuser();
            if (getAssignCont > 0)
            {

                Model.WayBillNo = Model.WayBillNo.ToUpper();
            }
            else
            {
                Model.WayBillNo = "";
            }
            GetTruckId.status = true;
            // Model.UnitID = myHelper.getUserLocation();
            db.ExitTrucks.Add(Model);
           
            await db.SaveChangesAsync();
            ViewBag.Truck = 0;
            return View("index");
        }

        public IActionResult AddExitTruck(int Id)
        {
            ViewBag.TruckEntryId = Id;
            return PartialView("AddTruckExit");

        }

        [Authorize(Policy = "ExitTruckPolicy")]
        public IActionResult AddExitTruckNoPayment(int Id)
        {
            ViewBag.TruckEntryId = Id;
            return PartialView("AddTruckExitNoPayment");

        }

        [Authorize(Policy = "ExitTruckPolicy")]
        [HttpPost]
        public async Task<IActionResult> AddExitTruck(ExitTruck model)
        {

            if (ModelState.IsValid)
            {
                ViewBag.Truck = 0; // model.TruckEntryId;
                var getTruckEntry = db.TruckEntries.Where(i => i.TruckEntryId == model.TruckEntryId).FirstOrDefault();

                var getExit = db.ExitTrucks.Where(i =>
                    i.status == false && i.TruckEntryId == model.TruckEntryId &&
                    (i.InterchangeNo == null || i.InterchangeNo == "")).Count();
                var getExitDetails = db.ExitTrucks.Where(i =>
                    i.status == false && i.TruckEntryId == model.TruckEntryId &&
                    (i.InterchangeNo != null || i.InterchangeNo == "")).FirstOrDefault();
                var getTruckRegisted =
                    db.TruckRegisters.Where(i => i.TruckID == getTruckEntry.TruckID).FirstOrDefault();
                var checkPayment = db.WaitingAreas
                    .Where(i => i.TruckEntryId == model.TruckEntryId && i.InvoiceNo == null).Count();

                if (getExit > 0)
                {
                    TempData["ErrorMessage"] = "Truck Already Exited";
                }
                else
                {
                    if (checkPayment > 0)
                    {
                        TempData["ErrorMessage"] =
                            "Half Load / Waiting Area payment information not updated. Update payment Information at Half Load Area / Waiting Area payment";
                    }
                    else
                    {
                        var getUserID = myHelper.GetLoggedInuser();
                        if (getExitDetails != null)
                        {
                            getExitDetails.CreatedBy = getUserID;
                            getExitDetails.DateExit = DateTime.UtcNow;
                            getExitDetails.status = true;
                        }
                        else
                        {
                            model.CreatedBy = getUserID;
                        }

                        getTruckRegisted.IsAvailable = true;
                        if (model.ReleaseInstruction == "H/H")
                        {
                            getExitDetails.WayBillNo = getExitDetails.InterchangeNo;
                        }



                        //db.ExitTrucks.Add(model);
                        getTruckEntry.status = true;
                        if (getExitDetails == null)
                        {
                            db.ExitTrucks.Add(model);
                        }

                        await db.SaveChangesAsync();
                        TempData["Message"] = "Truck Exited successfully";

                        if (getExitDetails != null)
                        {

                            //Sending waybill Email When Exited Staffed
                            if (getExitDetails.ReleaseInstruction == "Stuffed")
                            {
                                var getWaybillRecipient =
                                    db.wayBillMailRecipients.Where(i => i.IsDeleted == false).ToList();
                                var getContainers = db.ContainerAssignments.Where(i =>
                                    i.IsDeleted == false && i.TruckEntryId == model.TruckEntryId).ToList();
                                // var getTruck = db.TruckRegisters.Where(i => i.TruckID == model.TruckEntry.TruckID).FirstOrDefault();

                                var AllData = "";
                                var getTable = "";
                                // var getRecipient = "";
                                foreach (var i in getContainers)
                                {
                                    var space = " ";
                                    AllData += i.containerNo;
                                    getTable += "<tr><td>" + i.containerNo + "</td><td>" + i.ContainerLoadingSatus +
                                                "</td><td>" +
                                                i.DateLoaded.ToShortDateString() + "</td></tr>";
                                }


                                InternetAddressList getRecipient = new InternetAddressList();

                                foreach (var r in getWaybillRecipient)
                                {
                                    // var Comma = ",";
                                    //  getRecipient += r.Email+Comma;
                                    getRecipient.Add(new MailboxAddress(r.Email));
                                }

                                try
                                {
                                    MimeMessage message = new MimeMessage();
                                    MailboxAddress from = new MailboxAddress("GPHA Truck Tracking",
                                        "ITSupport@ghanaports.gov.gh");
                                    message.From.Add(from);
                                    MailboxAddress to = new MailboxAddress("transit@ghanaports.gov.gh");
                                    //   MailboxAddress cc = new MailboxAddress("abnite@gmail.com,quarshie86@yahoo.com");
                                    message.To.Add(to);
                                    message.Cc.AddRange(getRecipient);
                                    //message.Cc.Add(cc);
                                    message.Subject = "Track From Transit Devanning";
                                    BodyBuilder bodyBuilder = new BodyBuilder();
                                    bodyBuilder.HtmlBody =
                                        "<p>Dear Sir/Madam,</p><p>Truck with Truck Number :" +
                                        getTruckRegisted.TruckNo + "  was assigned with Interchange No :" +
                                        model.InterchangeNo + " on Date :" + DateTime.UtcNow + ".</p> " +
                                        "<p>The Truck is heading towards Transit Car Park for WayBill.</p>" +
                                        "<p>Find below all containers assigned to the Truck.</p>" +
                                        "<p> <table border='1' cellspacing='0' cellpadding='0'><thead><tr><th>Container No</th><th>Loading Status</th><th>Date Loaded</th></tr></thead>" +
                                        "<tbody>" + getTable + "</tbody></table></p>" +
                                        "<p>Thank You.</em ></p ><p><em> TRUCK TRACKING SYSTEM </em></p> ";
                                    // "<h1>Hello World! '" +model.ProblemDesc+"'</h1>";
                                    bodyBuilder.TextBody =
                                        "<p>Dear Sir/Madam,</p><p>Truck with Truck Number :" +
                                        getTruckRegisted.TruckNo + "  was assigned with Interchange No :" +
                                        model.InterchangeNo + " on Date :" + DateTime.UtcNow + ".</p> " +
                                        "<p>The Truck is heading towards Transit Car Park for WayBill.</p>" +
                                        "<p>Find below all containers assigned to the Truck.</p>" +
                                        "<p> <table border='1' cellspacing='0' cellpadding='0'><thead><tr><th>Container No</th><th>Loading Status</th><th>Date Loaded</th></tr></thead>" +
                                        "<tbody>" + getTable + "</tbody></table></p>" +
                                        "<p>Thank You.</em ></p ><p><em> TRUCK TRACKING SYSTEM </em></p> ";
                                    message.Body = bodyBuilder.ToMessageBody();
                                    SmtpClient client = new SmtpClient();
                                    client.Connect("smtp.office365.com", 587,
                                        MailKit.Security.SecureSocketOptions.StartTls);
                                    //client.se;
                                    client.Authenticate("ITSupport@ghanaports.gov.gh", "computer");
                                    client.Send(message);
                                    client.Disconnect(true);
                                    client.Dispose();
                                }
                                catch (Exception ex)
                                {
                                    TempData["ErrorMessage"] = ex.Message + "Email not Sent";

                                }
                            }
                        }
                    }

                }

            }

            return View("Index");
        }

        [Authorize(Policy = "ExitTruckPolicy")]
        [HttpPost]
        public async Task<IActionResult> AddExitTruckNoPayment(ExitTruck model)
        {

            if (ModelState.IsValid)
            {
                ViewBag.Truck = 0;// model.TruckEntryId;
                var getTruckEntry = db.TruckEntries.Where(i => i.TruckEntryId == model.TruckEntryId).FirstOrDefault();

                var getExit = db.ExitTrucks.Where(i => i.status == false && i.TruckEntryId == model.TruckEntryId).Count();
                var getTruckRegisted = db.TruckRegisters.Where(i => i.TruckID == getTruckEntry.TruckID).FirstOrDefault();
                
              var checkPayment = db.WaitingAreas.Where(i => i.TruckEntryId == model.TruckEntryId && i.ExitDate == null).FirstOrDefault();

                var countWaitingArea= db.WaitingAreas.Where(i => i.TruckEntryId == model.TruckEntryId ).Count();

                var userName = User.Identity.Name;

                var staff = db.Users.Where(i => i.UserName == userName).FirstOrDefault();
                var getfreeDays = db.Units.Where(i => i.UnitID == staff.Location).FirstOrDefault();

                if (getExit > 0)
                {
                    TempData["ErrorMessage"] = "Truck Already Exited";
                }
                else
                {
                    DateTime StartDate = Convert.ToDateTime(checkPayment.EntryDate);
                    DateTime EndDate = Convert.ToDateTime(model.DateExit);
                    int days = 1 + ((EndDate - StartDate).Days);
                    int payableDays = 0;
                    int getFreeDay= Convert.ToInt32(getfreeDays.UnitFreeDays);

                    if (countWaitingArea>1)
                    {
                        getFreeDay = 0;
                    }

                    payableDays = days - getFreeDay;


                    checkPayment.ExitDate = model.DateExit;
                    checkPayment.DaysSpent = days;
                    checkPayment.PayableDays=payableDays;
                   
                        model.CreatedBy = myHelper.GetLoggedInuser();
                        getTruckRegisted.IsAvailable = true;
                        db.ExitTrucks.Add(model);
                        getTruckEntry.status = true;
                        await db.SaveChangesAsync();
                        TempData["Message"] = "Truck Added successfully";
                    

                }

            }
            return View("Index");
        }


        //Add Interchange

        public IActionResult Interchange()
        {
            ViewBag.Truck = 0;
            return View ("Interchange");

        }
        
        public IActionResult AddInterchange(int Id,  string DO, string Agency, string Goods, string BL)
        {
            ViewBag.TruckEntryId = Id;
            ViewBag.BL = BL;
            ViewBag.DO = DO;
            ViewBag.Agency = Agency;
            ViewBag.Goods = Goods;
            return PartialView("AddTruckInterchange");

        }
        [HttpPost]
        //public IActionResult AddInterchange2(int Id,  string DO, string Agency, string Goods, string BL)
        public IActionResult AddInterchange2([FromBody]InterChangeValuesViewModel data)
        {
            ViewBag.TruckEntryId = data.Id;
            ViewBag.BL = data.BL;
            ViewBag.DO = data.DO;
            ViewBag.Agency = data.Agency;
            ViewBag.Goods = data.Goods;
            return PartialView("AddTruckInterchange");

        }
        [Authorize(Policy = "TruckInterchangePolicy")]
        [HttpPost]
        public async Task<IActionResult> AddInterchange(TruckInterchange model)
        {

            if (ModelState.IsValid)
            {
                var getInterchangeNo = myHelper.GenerateInterchange(model.TruckEntryId).Result;
                ViewBag.Truck = 0;// model.TruckEntryId;
                var getTruckEntry = db.TruckEntries.Where(i => i.TruckEntryId == model.TruckEntryId).FirstOrDefault();

                var getExit = db.ExitTrucks.Where(i => i.status == false && i.TruckEntryId == model.TruckEntryId && i.InterchangeNo==model.InterchangeNo).Count();
                var getTruckRegisted = db.TruckRegisters.Where(i => i.TruckID == getTruckEntry.TruckID).FirstOrDefault();
                var checkPayment = db.WaitingAreas.Where(i => i.TruckEntryId == model.TruckEntryId && i.InvoiceNo == null).Count();
                var checkInterchangeNo =
                    await db.ExitTrucks.Where(i => i.InterchangeNo == model.InterchangeNo).CountAsync();
                
                if (getTruckEntry.LoadingType == "H/H")
                {
                    if (string.IsNullOrEmpty(model.SealNo))
                    {
                        TempData["ErrorMessage"] = "Seal Number cannot be empty. try again";
                        ViewBag.Truck = model.TruckEntryId;
                        return View("Interchange");
                    }
                              
                }

                if (getExit > 0)
                {
                    TempData["ErrorMessage"] = "Truck Already Exited";
                }
                else
                {
                    if (checkPayment > 0)
                    {
                        TempData["ErrorMessage"] = "Waiting payment information not updated. Update payment Information at Waiting Area";
                    }
                    else
                    {
                        if (checkInterchangeNo > 0)
                        {
                            TempData["ErrorMessage"] = "Interchange Number as been Assign to a different Truck";
                        }
                        else
                        {

                            ExitTruck truckExit = new ExitTruck();

                            // var interchangeToken = await myHelper.GenerateInterchageToken();
                            truckExit.IntechangeAddedBy = myHelper.GetLoggedInuser();
                            truckExit.InterchangeNo =getInterchangeNo;
                           // truckExit.InterchangeNo =model.InterchangeNo;
                            truckExit.InterchangeAddedDate = DateTime.UtcNow;
                            truckExit.TruckEntryId = model.TruckEntryId;
                            truckExit.ContainerCondition = model.ContainerCondition;
                            truckExit.ReleaseInstruction = model.ReleaseInstruction;
                            // truckExit.InterchangeToken = interchangeToken;

                            //getTruckRegisted.IsAvailable = true;
                            if (model.ReleaseInstruction == "H/H")
                            {
                                truckExit.WayBillNo = model.InterchangeNo;
                              
                            }

                            Interchange interchange = new Interchange
                            {
                                TruckEntryId = model.TruckEntryId,
                                FinalDate = model.ExitingDate,
                                BLNo = model.BL,
                                DONo = model.DO,
                                DriverNo = model.DriversPhoneNo,
                                Destination = model.Destination,
                                InterchangeNo = getInterchangeNo,
                                GoodDescription = model.GoodsDescription,
                                TruckBackNo = model.TruckBackNo,
                                Agency = model.Agency,
                                AgentName = model.AgentName,
                                AgentPhoneNo = model.AgentPhoneNo,
                                AgentId = model.AgentIDNo,
                                SealNumber = model.SealNo,
                                ShippingLineReferenceNo = model.ShippingLineReferenceNo,
                                AddedBy = myHelper.GetLoggedInuser()

                            };

                           await db.ExitTrucks.AddAsync(truckExit);
                           await db.Interchanges.AddAsync(interchange);
                           //getTruckEntry.status = true;
                            await db.SaveChangesAsync();
                            TempData["Message"] = "Truck Interchange Added successfully";
                        }

                    }

                }

            }
            ViewBag.Truck = model.TruckEntryId;
            return View("Interchange");
        }

        private byte[] ConvertImageToBytes(Image img)
        {
            using (MemoryStream ms=new MemoryStream())
            {
                img.Save(ms,System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        private byte[] ConvertBitmapToBytes(Bitmap bitmap)
        {
            using (MemoryStream ms=new MemoryStream())
            {
                bitmap.Save(ms,System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        public async Task<IActionResult>  PrintInterchange(string Id)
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
                string baseUrl = "https://opsservices.ghanaports.net/Truck/"; // Base URL of your application
                string printInterchangeUrl = $"{baseUrl}ExitTruck/PrintInterchange/{Id}"; // Constructed URL

                string printInterchangeLink = $"<a href='{printInterchangeUrl}' target='_blank'>View Interchange</a>";

               
                 
                string jsonData2 = "{" +
                                   "\"View Interchange Link\": \""+printInterchangeLink+"\""+
                                   "\"Truck No\": \""+getInterchange.TruckEntry.TruckRegister.TruckNo+"\",\"Driver Name\": \""+getInterchange.TruckEntry.Driver.FirstName+" ("+getInterchange.TruckEntry.Driver.LicenseNo+")\"," +
                                   "\"Driver PhoneNo\": \""+getInterchange.DriverNo+"\",\"Entry date\": \""+getInterchange.TruckEntry.DateArrival.ToShortDateString() +"\",\"Final Date\": \""+getInterchange.FinalDate.Value.ToShortDateString()+"\"," +
                                   "\"From\": \""+getInterchange.TruckEntry.Unit.UnitName+"\",\"Truck Destination\": \""+getInterchange.Destination +"\",\"InterchangeNo\": \""+Id+"\"," +
                                   "\"Containers\": \""+containers+"\",\"Agency\": \""+getInterchange.Agency +"\",\"Date Printer\": \""+getInterchange.DateAdded.Value.ToShortDateString()+"\"}";

                var getContainerInfo = await db.ContainerAssignments
                    .Where(i => i.TruckEntryId == getInterchange.TruckEntryId)
                    .ToListAsync();

                
               /* BarcodeFonts bec= new BarcodeFonts();
                bec.BarcodeType=BarcodeFonts.BarcodeEnum.Code128Auto;		
                bec.Data="12345678";
                bec.encode();
                string  Barcode=bec.EncodedData;  
                string BarcodeText=bec.HumanText; */ 
                
                Barcode barcode = new Barcode();
              /* barcode.Encode(TYPE.CODE39Extended, jsonData, Color.Black, Color.White,  1000, 250);
               Image img = barcode.EncodedImage; 
               var data = ConvertImageToBytes(img);
                // Pass the image data to the view using ViewData
                ViewData["ImageData"] = Convert.ToBase64String(data); // Convert the byte array to a base64 string
*/
             // barcode.IncludeLabel = true; // Include the human-readable label
              Image img = barcode.Encode(BarcodeLib.TYPE.CODE128, jsonData, Color.Black, Color.White, 600, 100); 
              //  Image img1 = barcode.Encode(BarcodeLib.TYPE., jsonData, Color.Black, Color.White, 600, 100);
                  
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
    
           /* // Generate barcode using BarcodeLib
            Barcode barcode = new Barcode();
            System.Drawing.Image img = barcode.Encode(TYPE.CODE39, dataString, Color.Black, Color.White, 250, 100);
            // Convert System.Drawing.Image to ImageSharp Image
             var memoryStream = new MemoryStream();
            img.Save(memoryStream, System.Drawing.Imaging.ImageFormat.Png);
            memoryStream.Seek(0, SeekOrigin.Begin);
            Image<Rgba32> imageSharp = Image.Load<Rgba32>(memoryStream);

            // You can now use ImageSharp to process this image
            // For example, resizing (optional)
            imageSharp.Mutate(x => x.Resize(250, 100));

            // Convert ImageSharp Image to Base64 for web display
             var finalStream = new MemoryStream();
            imageSharp.Save(finalStream, new PngEncoder());
            finalStream.Seek(0, SeekOrigin.Begin);
            string base64Image = Convert.ToBase64String(finalStream.ToArray());

            // Prepare the model for the view
            BarcodeReader barcodeReader = new BarcodeReader
            {
                BarcodeImage = "data:image/png;base64," + base64Image
            };*/

            return View("PrintInterchange");
        }

        public IActionResult AllInterchange()
        {
            return View("AllInterchange");
        }

        [Authorize(Policy = "DeleteTruckInterchangePolicy")]
        public async Task<IActionResult> DeleteInterchange( int Id)
        {
            return PartialView("DeleteInterchange");
        }

        [Authorize(Policy = "DeleteTruckInterchangePolicy")]
        [HttpPost]
        public async Task<IActionResult> DeleteInterchange( int Id,DeleteViewModel Model)
        {
            try
            {
                if (Id!=0 ) 
                { 
                    var getInterchange= db.Interchanges.Where(i => i.InterchangeId == Id).FirstOrDefault();

                    if (getInterchange != null)
                    {
                        if (getInterchange.IsDeleted == false)
                        {
                            var getExitTruckDetails = db.ExitTrucks
                                .Where(i => i.InterchangeNo == getInterchange.InterchangeNo).FirstOrDefault();
                            if (getExitTruckDetails != null)
                            {
                                if (getExitTruckDetails.DateExit == DateTime.MinValue)
                                {
                                    getInterchange.DeleteReason = Model.DeleteReason;
                                    getInterchange.IsDeleted = true;
                                    getInterchange.DateDeleted = DateTime.UtcNow;
                                    getInterchange.DeletedBy = myHelper.GetLoggedInuser();

                            
                                    db.ExitTrucks.Remove(getExitTruckDetails);
                                    
                                }
                                else
                                {
                                    TempData["ErrorMessage"] = "Interchange No " +getInterchange.InterchangeNo+ " Cannot be deleted because truck has already Exited";

                                }
                                
                            }

                            await db.SaveChangesAsync();
                            TempData["Message"] = "Interchange No for "+getInterchange.InterchangeNo + " deleted Successfully";
                        }
                        else
                        {
                            TempData["ErrorMessage"] = "Interchange No " +getInterchange.InterchangeNo+ " already deleted";
                        }
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Interchange No " +getInterchange.InterchangeNo+ " already deleted or do not exist";
                    }
                } 
            }
            catch (Exception e)
            {
                TempData["ErrorMessage"] = e.Message;
            }
            return View("AllInterchange");
        }

        [HttpPost]
        public async Task<IActionResult> ViewInterchange( string InterchangeNo)
        {
            try
            {
                ViewData["interchnageNo"] = InterchangeNo;
                string jsonData = "{\"InterchangeNo\": \""+InterchangeNo+"\"}";

                string containers = "";

                var getInterchange = await db.Interchanges.Where(i => i.InterchangeNo == InterchangeNo && i.IsDeleted != true)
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
               
                
                string jsonData2 = "{\"Truck No\": \""+getInterchange.TruckEntry.TruckRegister.TruckNo+"\",\"Driver Name\": \""+getInterchange.TruckEntry.Driver.FirstName+" ("+getInterchange.TruckEntry.Driver.LicenseNo+")\"," +
                                   "\"Driver PhoneNo\": \""+getInterchange.DriverNo+"\",\"Entry date\": \""+getInterchange.TruckEntry.DateArrival.ToShortDateString() +"\",\"Final Date\": \""+getInterchange.FinalDate.Value.ToShortDateString()+"\"," +
                                   "\"From\": \""+getInterchange.TruckEntry.Unit.UnitName+"\",\"Truck Destination\": \""+getInterchange.Destination +"\",\"InterchangeNo\": \""+InterchangeNo+"\"," +
                                   "\"Containers\": \""+containers+"\",\"Agency\": \""+getInterchange.Agency +"\",\"Date Printer\": \""+getInterchange.DateAdded.Value.ToShortDateString()+"\"}";

                var getContainerInfo = await db.ContainerAssignments
                    .Where(i => i.TruckEntryId == getInterchange.TruckEntryId)
                    .ToListAsync();

                
                Barcode barcode = new Barcode();
             // barcode.IncludeLabel = true; // Include the human-readable label
              Image img = barcode.Encode(BarcodeLib.TYPE.CODE128, jsonData, Color.Black, Color.White, 600, 100); 
              //  Image img1 = barcode.Encode(BarcodeLib.TYPE., jsonData, Color.Black, Color.White, 600, 100);
                  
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
            catch (Exception)
            {
                throw;
            }
            return View("PrintInterchange");
        }

        
        public IActionResult AllInterchange2()
        {
            return View("AllInterchange2");
        }
        public IActionResult AllInterchange3()
        {
            return View("AllInterchange3");
        }
        public async Task<IActionResult> GetData(int draw, int start, int length, string searchValue)
        {
            try
            {

            var query = db.Interchanges.Where(i => i.IsDeleted==false)
                .Include(i => i.TruckEntry)
                .ThenInclude(te => te.Unit)
                .Include(i => i.TruckEntry)
                .ThenInclude(te => te.TruckRegister)
                .Include(i => i.TruckEntry)
                .ThenInclude(te => te.Driver)
                .Include(i => i.AddedBy)
                .OrderByDescending(i => i.TruckEntry.DateCreated)
                .Select(i => new {
                    i.InterchangeNo,
                    i.TruckEntry.TruckRegister.TruckNo,
                    DriverName = i.TruckEntry.Driver.FirstName + " " + i.TruckEntry.Driver.LastName,
                    i.TruckEntry.DateArrival,
                    UnitName = i.TruckEntry.Unit.UnitName,
                    DateCreated=i.DateAdded.Value,
                    i.AddedBy.FirstName,
                    i.AddedBy.LastName,
                    i.InterchangeId,
                    ExitStatus = db.ExitTrucks.Any(et =>et.InterchangeNo == i.InterchangeNo && et.DateExit != DateTime.MinValue) ? "Exit" : "Pending" // Check if any ExitTruck records signify an exit
                    //CanDelete = !i.TruckEntry..ExitTrucks.Any() // Adjust based on your logic
                });
            
            
            // Apply search filter
            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(i =>
                    i.InterchangeNo.Contains(searchValue) ||
                    i.TruckNo.Contains(searchValue) ||
                    i.DriverName.Contains(searchValue) ||
                    i.UnitName.Contains(searchValue)
                );
            }

            var recordsTotal = await query.CountAsync();
            var data = await query.Skip(start).Take(length).ToListAsync();

            var dataProjected = data.Select(i => new {
                i.TruckNo,
                i.DriverName,
                i.InterchangeNo,
                DateArrival = i.DateArrival.ToString("dd MMM, yyyy hh:mm").ToUpper(),
                DateCreated = i.DateCreated.ToString("dd MMM, yyyy").ToUpper(),
                CreatedBy = i.FirstName.ToUpper() + " " + i.LastName.ToUpper(),
                Actions = GenerateActionButtonsHtml(i.InterchangeNo, /*i.CanDelete,*/ i.InterchangeId) // Generates action buttons HTML
            });

            return Json(new {
                draw = draw,
                recordsTotal = recordsTotal,
                recordsFiltered = recordsTotal, // Adjust if you implement filtering
                data = dataProjected
            });
            
            }
            catch (Exception ex)
            {
                // Log the exception
            //    logger.LogError(ex, "An error occurred while fetching data.");
        
                // Return an error response
                return StatusCode(500, "An error occurred while processing your request.");
            }
            
            
        }

        private string GenerateActionButtonsHtml(string interchangeNo, /*bool canDelete,*/ int interchangeId)
        {
            var viewButton = $"<a href='/YourController/PrintInterchange/{interchangeNo}' class='btn btn-primary btn-sm'>View</a>";
            var deleteButton = "";// = canDelete ? $"<a href='/YourController/DeleteInterchange/{interchangeId}' class='btn btn-danger btn-sm' data-toggle='modal' data-target='#globalModal'>Delete</a>" : "";
            return viewButton + " " + deleteButton;
        }
        public async Task<JsonResult> GetInterchanges( DataTableRequest request)
        {
            try
            {
                 var query = db.Interchanges
                .Where(i => i.IsDeleted==false)
                .Include(i => i.TruckEntry)
                .ThenInclude(te => te.Unit)
                .Include(i => i.TruckEntry)
                .ThenInclude(te => te.TruckRegister)
                .Include(i => i.TruckEntry)
                .ThenInclude(te => te.Driver)
                .Include(i => i.AddedBy)
                .OrderByDescending(i => i.TruckEntry.DateCreated)
                .Select(i => new
                {
                    i.InterchangeNo,
                    InterchangeID=i.InterchangeId,
                    TruckNo = i.TruckEntry.TruckRegister.TruckNo,
                    DriverName = i.TruckEntry.Driver.FirstName + " " + i.TruckEntry.Driver.LastName,
                    UnitName = i.TruckEntry.Unit.UnitName,
                    DateArrival = i.TruckEntry.DateArrival.ToString("dd MMM, yyyy"),
                    DateCreated = i.TruckEntry.DateCreated.ToString("dd MMM, yyyy"),
                    InterchangeNumber=i.InterchangeNo,
                    loadingType=i.TruckEntry.LoadingType,
                    AddedBy = i.AddedBy.FirstName + " " + i.AddedBy.LastName,
                    ExitStatus = db.ExitTrucks.Any(et => et.InterchangeNo == i.InterchangeNo && et.DateExit != DateTime.MinValue) ? "Exit" : "Pending"
                })
                .AsQueryable();
            
            // Filtering logic here (if you have search functionality)
            if (!string.IsNullOrEmpty(request.Search?.Value))
            {
                query = query.Where(c => 
                    c.InterchangeNumber.Contains(request.Search.Value) || 
                    c.TruckNo.Contains(request.Search.Value) || 
                    c.DriverName.Contains(request.Search.Value) ||
                    c.UnitName.Contains(request.Search.Value));
            }


            // Further filtering, sorting, and pagination logic here, similar to the initial example
            // Note: Ensure you implement sorting and pagination as needed based on DataTables request parameters

            var filteredCount = await query.CountAsync();

            var data = await query.Skip(request.Start).Take(request.Length).ToListAsync();

            return Json(new
            {
                draw = request.Draw,
                recordsTotal = filteredCount,
                recordsFiltered = filteredCount, // Or adjust if you add further filtering
                data = data
            });

            }
            catch (Exception e)
            { 
                var checkError=e.Message;
            }

            return null;
        }


        #region Transfer Note
        
          public IActionResult SearchTruckTransferNote(ExitTruckViewModel model)
        {
            int getLocation = myHelper.getUserLocation();
            // var checkCon=from s in db.ContainerDetails join a in db.Assignments on s.ContainerID equals a.ContainerID 
            var GetTruckCount = db.TruckRegisters.Where(i => i.TruckNo == model.TruckNo && i.IsDeleted == false).Count();
            if (GetTruckCount > 0)
            {
                var GetTruckinfo = db.TruckRegisters.Where(i => i.TruckNo == model.TruckNo && i.IsDeleted == false).FirstOrDefault();
                var TruckCount = db.TruckEntries.Where(i => i.TruckID == GetTruckinfo.TruckID && i.status == false && i.IsDeleted == false && i.UnitID == getLocation).Count();
                var GetTruckId = db.TruckEntries.Where(i => i.TruckID == GetTruckinfo.TruckID && i.status == false && i.IsDeleted == false && i.UnitID == getLocation).Include(i => i.Unit).FirstOrDefault();


                if (TruckCount > 0)
                {
                    ViewBag.Truck = GetTruckId.TruckEntryId;
                    return View("TransferNote");
                }
                else
                {
                    ViewBag.Truck = 0;
                    TempData["ErrorMessage"] = model.TruckNo + " Truck is not at the Terminal. No Record Found";
                    return View("TransferNote");
                }

            }
            else
            {
                ViewBag.Truck = 0;
                TempData["ErrorMessage"] = model.TruckNo + " Truck is not at the Terminal. No Record Found";
                return View("TransferNote");
            }

        }
        
        public IActionResult TransferNote()
        {
            ViewBag.Truck = 0;
            return View ("TransferNote");
        }
        
         [HttpPost]
        //public IActionResult AddInterchange2(int Id,  string DO, string Agency, string Goods, string BL)
        public IActionResult AddTransferNote2([FromBody]InterChangeValuesViewModel data)
        {
            ViewBag.TruckEntryId = data.Id;
            ViewBag.BL = data.BL;
            ViewBag.DO = data.DO;
            ViewBag.Agency = data.Agency;
            ViewBag.Goods = data.Goods;
            return PartialView("AddTransferNote");

        }
        [Authorize(Policy = "TruckInterchangePolicy")]
        [HttpPost]
        public async Task<IActionResult> AddTransferNote(TruckInterchange model)
        {
            if (ModelState.IsValid)
            {
                var getInterchangeNo = myHelper.GenerateTransferNoteNo(model.TruckEntryId).Result;
                ViewBag.Truck = 0;// model.TruckEntryId;
                var getTruckEntry = await db.TruckEntries.Where(i => i.TruckEntryId == model.TruckEntryId).FirstOrDefaultAsync();

                var getExit =await db.ExitTrucks.Where(i => i.status == false && i.TruckEntryId == model.TruckEntryId && (i.InterchangeNo !=null || i.InterchangeNo!="")).CountAsync();
                var getTruckRegisted =await db.TruckRegisters.Where(i => i.TruckID == getTruckEntry.TruckID).FirstOrDefaultAsync();
                
                if (getTruckEntry.LoadingType == "H/H")
                {
                    if (string.IsNullOrEmpty(model.SealNo))
                    {
                        TempData["ErrorMessage"] = "Seal Number cannot be empty. try again";
                        ViewBag.Truck = model.TruckEntryId;
                        return View("TransferNote");
                    }
                              
                }

                if (getExit > 0)
                {
                    TempData["ErrorMessage"] = "Truck Already Exited";
                }
                else
                {
                    var getTransferNote= await db.TransferNotes.Where(i => i.TruckEntryId == model.TruckEntryId && i.arrivalStatus==false).FirstOrDefaultAsync();

                    if (getTransferNote != null)
                    {
                        TempData["ErrorMessage"] = "Truck Transfer Note already Added";
                        ViewBag.Truck = model.TruckEntryId;
                        return View("TransferNote");
                    }

                    TransferNote interchange = new TransferNote
                    {
                        TruckEntryId = model.TruckEntryId,
                        FinalDate = model.ExitingDate,
                        BLNo = model.BL,
                        DONo = model.DO,
                        DriverNo = model.DriversPhoneNo,
                        Destination = model.Destination,
                        TransferNoteNo = getInterchangeNo,
                        GoodDescription = model.GoodsDescription,
                        TruckBackNo = model.TruckBackNo,
                        Agency = model.Agency,
                        AgentName = model.AgentName,
                        AgentPhoneNo = model.AgentPhoneNo,
                        AgentId = model.AgentIDNo,
                        SealNumber = model.SealNo,
                        ShippingLineReferenceNo = model.ShippingLineReferenceNo,
                        AddedBy = myHelper.GetLoggedInuser()
                    };

                    await db.TransferNotes.AddAsync(interchange);
                    await db.SaveChangesAsync();
                    TempData["Message"] = "Truck Transfer Note Added successfully";
                }

            }
            ViewBag.Truck = model.TruckEntryId;
            return View("TransferNote");
        }
        
        public async Task<IActionResult>  PrintTransferNote(string Id)
        {
            try
            {
                ViewData["interchnageNo"] = Id;
                string jsonData = "{\"InterchangeNo\": \""+Id+"\"}";

                string containers = "";

                var getInterchange = await db.TransferNotes.Where(i => i.TransferNoteNo == Id && i.IsDeleted != true)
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
                string baseUrl = "https://opsservices.ghanaports.net/Truck/"; // Base URL of your application
                string printInterchangeUrl = $"{baseUrl}ExitTruck/PrintTransferNote/{Id}"; // Constructed URL

                string printInterchangeLink = $"<a href='{printInterchangeUrl}' target='_blank'>View Interchange</a>";

               
                 
                string jsonData2 = "{" +
                                   "\"View Interchange Link\": \""+printInterchangeLink+"\""+
                                   "\"Truck No\": \""+getInterchange.TruckEntry.TruckRegister.TruckNo+"\",\"Driver Name\": \""+getInterchange.TruckEntry.Driver.FirstName+" ("+getInterchange.TruckEntry.Driver.LicenseNo+")\"," +
                                   "\"Driver PhoneNo\": \""+getInterchange.DriverNo+"\",\"Entry date\": \""+getInterchange.TruckEntry.DateArrival.ToShortDateString() +"\",\"Final Date\": \""+getInterchange.FinalDate.Value.ToShortDateString()+"\"," +
                                   "\"From\": \""+getInterchange.TruckEntry.Unit.UnitName+"\",\"Truck Destination\": \""+getInterchange.Destination +"\",\"InterchangeNo\": \""+Id+"\"," +
                                   "\"Containers\": \""+containers+"\",\"Agency\": \""+getInterchange.Agency +"\",\"Date Printer\": \""+getInterchange.DateAdded.Value.ToShortDateString()+"\"}";

                var getContainerInfo = await db.ContainerAssignments
                    .Where(i => i.TruckEntryId == getInterchange.TruckEntryId)
                    .ToListAsync();

                
               /* BarcodeFonts bec= new BarcodeFonts();
                bec.BarcodeType=BarcodeFonts.BarcodeEnum.Code128Auto;		
                bec.Data="12345678";
                bec.encode();
                string  Barcode=bec.EncodedData;  
                string BarcodeText=bec.HumanText; */ 
                
                Barcode barcode = new Barcode();
              /* barcode.Encode(TYPE.CODE39Extended, jsonData, Color.Black, Color.White,  1000, 250);
               Image img = barcode.EncodedImage; 
               var data = ConvertImageToBytes(img);
                // Pass the image data to the view using ViewData
                ViewData["ImageData"] = Convert.ToBase64String(data); // Convert the byte array to a base64 string
*/
             // barcode.IncludeLabel = true; // Include the human-readable label
              Image img = barcode.Encode(BarcodeLib.TYPE.CODE128, jsonData, Color.Black, Color.White, 600, 100); 
              //  Image img1 = barcode.Encode(BarcodeLib.TYPE., jsonData, Color.Black, Color.White, 600, 100);
                  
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
    
           /* // Generate barcode using BarcodeLib
            Barcode barcode = new Barcode();
            System.Drawing.Image img = barcode.Encode(TYPE.CODE39, dataString, Color.Black, Color.White, 250, 100);
            // Convert System.Drawing.Image to ImageSharp Image
             var memoryStream = new MemoryStream();
            img.Save(memoryStream, System.Drawing.Imaging.ImageFormat.Png);
            memoryStream.Seek(0, SeekOrigin.Begin);
            Image<Rgba32> imageSharp = Image.Load<Rgba32>(memoryStream);

            // You can now use ImageSharp to process this image
            // For example, resizing (optional)
            imageSharp.Mutate(x => x.Resize(250, 100));

            // Convert ImageSharp Image to Base64 for web display
             var finalStream = new MemoryStream();
            imageSharp.Save(finalStream, new PngEncoder());
            finalStream.Seek(0, SeekOrigin.Begin);
            string base64Image = Convert.ToBase64String(finalStream.ToArray());

            // Prepare the model for the view
            BarcodeReader barcodeReader = new BarcodeReader
            {
                BarcodeImage = "data:image/png;base64," + base64Image
            };*/

            return View("PrintTransferNote");
        }

        public async Task<JsonResult> GetTransferNotes(DataTableRequest request)
        {
            try
            {
                var query = db.TransferNotes
                    .Where(i => i.IsDeleted == false)
                    .Include(i => i.TruckEntry)
                    .ThenInclude(te => te.Unit)
                    .Include(i => i.TruckEntry)
                    .ThenInclude(te => te.TruckRegister)
                    .Include(i => i.TruckEntry)
                    .ThenInclude(te => te.Driver)
                    .Include(i => i.AddedBy)
                    .OrderByDescending(i => i.TruckEntry.DateCreated)
                    .Select(i => new
                    {
                        i.TransferNoteNo,
                        InterchangeID = i.TransferNoteId,
                        TruckNo = i.TruckEntry.TruckRegister.TruckNo,
                        DriverName = i.TruckEntry.Driver.FirstName + " " + i.TruckEntry.Driver.LastName,
                        UnitName = i.TruckEntry.Unit.UnitName,
                        DateArrival = i.TruckEntry.DateArrival.ToString("dd MMM, yyyy"),
                        DateCreated = i.DateAdded.Value.ToString("dd MMM, yyyy"),
                        InterchangeNumber = i.TransferNoteNo,
                        loadingType = i.TruckEntry.LoadingType,
                        AddedBy = i.AddedBy.FirstName + " " + i.AddedBy.LastName,
                        ExitStatus = i.arrivalStatus== true ? "Arrived" : "Not Arrived"
                    })
                    .AsQueryable();

                // Filtering logic here (if you have search functionality)
                if (!string.IsNullOrEmpty(request.Search?.Value))
                {
                    query = query.Where(c =>
                        c.InterchangeNumber.Contains(request.Search.Value) ||
                        c.TruckNo.Contains(request.Search.Value) ||
                        c.DriverName.Contains(request.Search.Value) ||
                        c.UnitName.Contains(request.Search.Value));
                }


                // Further filtering, sorting, and pagination logic here, similar to the initial example
                // Note: Ensure you implement sorting and pagination as needed based on DataTables request parameters

                var filteredCount = await query.CountAsync();

                var data = await query.Skip(request.Start).Take(request.Length).ToListAsync();

                return Json(new
                {
                    draw = request.Draw,
                    recordsTotal = filteredCount,
                    recordsFiltered = filteredCount, // Or adjust if you add further filtering
                    data = data
                });

            }
            catch (Exception e)
            {
                var checkError = e.Message;
            }

            return null;
        }


        public IActionResult AllTransferNotes()
        {
            return View("AllTransferNotes");
        }
        
        
            [Authorize(Policy = "DeleteTruckInterchangePolicy")]
        public async Task<IActionResult> DeleteTransferNotes( int Id)
        {
            return PartialView("DeleteTransferNote");
        }

        [Authorize(Policy = "DeleteTruckInterchangePolicy")]
        [HttpPost]
        public async Task<IActionResult> DeleteTransferNotes(int Id, DeleteViewModel Model)
        {
            try
            {
                if (Id != 0)
                {
                    var getInterchange = db.TransferNotes.Where(i => i.TransferNoteId == Id).FirstOrDefault();

                    if (getInterchange != null)
                    {
                        if (getInterchange.IsDeleted == false)
                        {
                            if (getInterchange.arrivalStatus == false)
                            {
                                getInterchange.DeleteReason = Model.DeleteReason;
                                getInterchange.IsDeleted = true;
                                getInterchange.DateDeleted = DateTime.UtcNow;
                                getInterchange.DeletedBy = myHelper.GetLoggedInuser();
                                
                                await db.SaveChangesAsync();
                                TempData["Message"] = "Transfer Note No for " + getInterchange.TransferNoteNo +
                                                      " deleted Successfully";
                            }
                            else
                            {
                                TempData["ErrorMessage"] = "Transfer Note No " + getInterchange.TransferNoteNo +
                                                           " Cannot be deleted because truck has Arrived";
                            }

                        }
                    }
                    else
                    {
                        TempData["ErrorMessage"] =
                            "Interchange No " + getInterchange.TransferNoteNo + " already deleted";
                    }
                }
                else
                {
                    TempData["ErrorMessage"] = "Transfer Note No already deleted or do not exist";
                }
            }
            catch (Exception e)
            {
                TempData["ErrorMessage"] = e.Message;
            }

            return View("AllTransferNotes");
        }



        #endregion
        
        
        //Container Condition
        public IActionResult ContainerCondition(int TruckId)
        {
            ViewBag.TruckId = TruckId;
            return View();
        }
        
        public IActionResult InterchangeFromCondition(int truckId)
        {
           // var truck = db.Trucks.Find(truckId); // Assuming you fetch the truck based on the ID
            ViewBag.Truck = truckId;
            return View("Interchange");
        }

        [HttpPost]
        public async Task<IActionResult> SubmitContainerCondition([FromBody] ContainerConditionSubmissionViewModel submission)
        {
            int TruckEntryId = submission.TruckId;
            var models = submission.ContainerData;
            //var urlToRedirect = Url.Action("InterchangeFromCondition", "ExitTruck");
            try
            {
               
                if (ModelState.IsValid)
                {
                    
                   // var getAssignmentID = models.Select(i=>i.AssignmentID).FirstOrDefault();
                    //var getTruckEntryId = await db.ContainerAssignments.Where(i => i.AssignmentID == getAssignmentID)
                 //       .Select(i => i.TruckEntryId).FirstOrDefaultAsync();
                    
                    //ViewBag.Truck = getContainerAssign;
                  //  TruckEntryId = getTruckEntryId;
                    
                    foreach (var model in models)
                    {
                        if (!db.ContainerConditions.Any(i => i.AssignmentID == model.AssignmentID && i.conditionTypeID == model.conditionTypeID &&
                                                             i.damagePart == model.damagePart))
                        {


                            var containerCondition = new ContainerCondition
                            {
                                AssignmentID = model.AssignmentID,
                                conditionTypeID = model.conditionTypeID,
                                damagePart = model.damagePart,
                                DamageDescription = model.DamageDescription,
                                Severity = model.Severity,
                                AddedBy = myHelper.GetLoggedInuser(),
                                DateAdded = DateTime.UtcNow,
                                IsDeleted = false
                            };
                            db.ContainerConditions.Add(containerCondition);
                        }

                        
                    }
        
                    await db.SaveChangesAsync();
                    TempData["Message"] = "Container condition added successfully";
                }

            }
            catch (Exception e)
            {
                TempData["MessageError"] = "Error Message: "+e.Message;
            }
            //return View("Interchange");
            var urlToRedirect = Url.Action("InterchangeFromCondition", "ExitTruck", new { truckId = TruckEntryId });

            return Json(new { success = true, redirectUrl = urlToRedirect });
        }
        
    }
}
