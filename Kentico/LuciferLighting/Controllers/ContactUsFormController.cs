using System.Collections.Generic;
using System.Web.Mvc;
using CMS.DocumentEngine.Types.Lucifer;
using CMS.DocumentEngine.Types.MEDIO;
using CMS.Helpers;
using CMS.SiteProvider;

using Kentico.PageBuilder.Web.Mvc;
using Kentico.Web.Mvc;
using CMS.EventLog;
using CMS.OnlineForms.Types;
using LuciferLighting.Models;
using System;
using System.Net.Mail;

namespace LuciferLighting.Controllers
{

    public class ContactUsFormController : Controller
    {
        int t = 1;
        /// <summary>
        /// Basic action that displays the feedback form.
        /// </summary>
        /// <summary>
        /// Basic action that displays the feedback form.
        /// </summary>
        [HttpGet]
        public ActionResult Fill()
        {
            ViewBag.Message = "New";
            return View("ContactUs");
        }

        /// <summary>
        /// Inserts the form data to the connected database when the feedback form is submitted.
        /// Accepts parameters posted from the feedback form via the FeedbackFormMessageModel.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Fill(ContactUsFormViewModel model)
        {
            try
            {
                // Validates the received form data based on the view model
                if (!ModelState.IsValid)
                {
                    ViewBag.Message = "Invalid data";
                    return View("ContactUs", model);
                }

                // Inserts the collected form data to the connected database
                InsertFeedbackFormItem(model);
                ViewBag.Message = "Saved";
                return View("ContactUs");
            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.INFORMATION, "ContactUsFormController.cs > ActionResult Fill", "", ex.Message);
                return null;
            }
        }

        // Inserts the collected data to the connected database (helper method)
        private void InsertFeedbackFormItem(ContactUsFormViewModel contactUsVM)
        {
            var item = new Lucifer_ContactUsItem
            {
                FirstName = contactUsVM.FirstName,
                LastName = contactUsVM.LastName,
                Email = contactUsVM.Email,
                Company = contactUsVM.Company,
                City = contactUsVM.City,
                State = contactUsVM.State,
                Country = contactUsVM.Country,
                Phone = contactUsVM.Phone,
                Interests = contactUsVM.Interests,
                Tradeshow = contactUsVM.Tradeshow,
                Magazine = contactUsVM.Magazine,
                WebSearch = contactUsVM.WebSearch,
                Advertisement = contactUsVM.Advertisement,
                Recommendation = contactUsVM.Recommendation,
                Architect = contactUsVM.Architect,
                Contractor = contactUsVM.Contractor,
                DistributorRepresentative = contactUsVM.DistributorRepresentative,
                Engineer = contactUsVM.Engineer,
                InteriorDesigner = contactUsVM.InteriorDesigner,
                LandscapeArchitect = contactUsVM.LandscapeArchitect,
                LightingDesigner = contactUsVM.LightingDesigner,
                Other = contactUsVM.Other
            };

            item.Insert();

            string body=string.Empty;
            string strHearFrom = string.Empty;
            bool isHearFromCheckboxChecked = false;
            string profession = string.Empty;
            bool isProfessionCheckboxChecked = false;
            if (contactUsVM.Tradeshow){ strHearFrom += "Tradeshow,";isHearFromCheckboxChecked = true; }
            if (contactUsVM.Magazine){ strHearFrom += "Magazine,"; isHearFromCheckboxChecked = true; }
            if (contactUsVM.WebSearch){ strHearFrom += "Web Search,"; isHearFromCheckboxChecked = true; }
            if (contactUsVM.Advertisement){ strHearFrom += "Advertisement,"; isHearFromCheckboxChecked = true; }
            if (contactUsVM.Recommendation){ strHearFrom += "Recommendation,";isHearFromCheckboxChecked = true; }
            if (isHearFromCheckboxChecked) { strHearFrom = ResHelper.GetString("contact.hearFrom") + "<br/>" + strHearFrom.Substring(0, strHearFrom.Length - 1); }

            if (contactUsVM.Architect) { profession += "Architect,"; isProfessionCheckboxChecked = true; }
            if (contactUsVM.Contractor) { profession += "Contractor,"; isProfessionCheckboxChecked = true; }
            if (contactUsVM.DistributorRepresentative) { profession += "Distributor/Representative,"; isProfessionCheckboxChecked = true; }
            if (contactUsVM.Engineer) { profession += "Engineer,"; isProfessionCheckboxChecked = true; }
            if (contactUsVM.InteriorDesigner) { profession += "Interior Designer,"; isProfessionCheckboxChecked = true; }
            if (contactUsVM.LandscapeArchitect) { profession += "Landscape Architect,"; isProfessionCheckboxChecked = true; }
            if (contactUsVM.LightingDesigner) { profession += "Lighting Designer,"; isProfessionCheckboxChecked = true; }
            if (!string.IsNullOrEmpty(contactUsVM.Other)) { profession += contactUsVM.Other+","; isProfessionCheckboxChecked = true; }
            if (isProfessionCheckboxChecked) { profession = ResHelper.GetString("contact.profession") + "<br/>" + profession.Substring(0, profession.Length - 1); }

            string contactPersonInfo = string.Empty;
            contactPersonInfo =ResHelper.GetString("contact.name") +": "+ contactUsVM.FirstName + (!string.IsNullOrEmpty(contactUsVM.LastName)?" "+ contactUsVM.FirstName:string.Empty)+"<br/>";
            if (!string.IsNullOrEmpty(contactUsVM.City))
            {
                contactPersonInfo += ResHelper.GetString("contact.city") + ": " + contactUsVM.City + "<br/>";
            }
            if (!string.IsNullOrEmpty(contactUsVM.State))
            {
                contactPersonInfo += ResHelper.GetString("contact.state") + ": " + contactUsVM.State + "<br/>";
            }
            if (!string.IsNullOrEmpty(contactUsVM.Country))
            {
                contactPersonInfo += ResHelper.GetString("contact.country") + ": " + contactUsVM.Country + "<br/>";
            }
            if (!string.IsNullOrEmpty(contactUsVM.Phone))
            {
                contactPersonInfo += ResHelper.GetString("common.Phone") + ": " + contactUsVM.Phone + "<br/>";
            }

            body = contactPersonInfo+contactUsVM.Interests + "<br/>" + strHearFrom + "<br/>" + profession;
            MailMessage mailMessage = new MailMessage();
            mailMessage.From = new MailAddress(contactUsVM.Email);
            mailMessage.To.Add(ResHelper.GetString("contact.sendEmailto"));
            mailMessage.Body = body;
            mailMessage.Sender = new MailAddress(contactUsVM.Email);
            mailMessage.Subject = ResHelper.GetString("contact.emailSubject");
            mailMessage.IsBodyHtml = true;
            
            SmtpClient smtpClient = new SmtpClient();
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.PickupDirectoryFromIis;
            smtpClient.UseDefaultCredentials = true;
            smtpClient.Host = "localhost";
            smtpClient.Send(mailMessage);
        }
    }
}