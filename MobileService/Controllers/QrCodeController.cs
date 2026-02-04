using QRCoder;
using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;

namespace MobileService.Controllers
{
    public class QrCodeController : ApiController
    {

        [Route("api/QrCode/GetQrCode")]
        [HttpGet]
        public HttpResponseMessage GetQrCode(string QrCodeValue)
        {
            // Sap_Api_Result _result = new Sap_Api_Result();
            //byte[] byteImage;

            //HttpResponseMessage Response = new HttpResponseMessage(HttpStatusCode.OK);
            //QRCodeGenerator qrGenerator = new QRCodeGenerator();
            //    QRCodeGenerator.QRCode qrCode = qrGenerator.CreateQrCode(QrCodeValue, QRCodeGenerator.ECCLevel.M);

            //    Bitmap bitMap = qrCode.GetGraphic(40);
            //    MemoryStream ms = new MemoryStream();
            //    bitMap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            //    byte[] byteImage = ms.ToArray();
            //    //File.WriteAllBytes("D:\\ImageQrcode.png", byteImage);
            //Response.Content = new ByteArrayContent(byteImage);
            //Response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

            ////
            //// _result.Data = byteImage;


            //return Response;


            HttpResponseMessage Response = new HttpResponseMessage(HttpStatusCode.OK);
            string level = "L";
            QRCodeGenerator.ECCLevel eccLevel = (QRCodeGenerator.ECCLevel)(level == "L" ? 0 : level == "M" ? 1 : level == "Q" ? 2 : 3);
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
           
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(QrCodeValue, eccLevel);

            QRCode qrCode = new QRCode(qrCodeData);

            Bitmap bitMap = qrCode.GetGraphic(40, Color.Black, Color.White,
                GetIconBitmap(), (int)0);

            MemoryStream ms = new MemoryStream();
            bitMap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            byte[] byteImage = ms.ToArray();

            Response.Content = new ByteArrayContent(byteImage);
            Response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");


            return Response;
        }
        private Bitmap GetIconBitmap()
        {
            Bitmap img = null;

            try
            {
                img = new Bitmap("0");
            }
            catch (Exception)
            {
            }

            return img;
        }
    }
}
