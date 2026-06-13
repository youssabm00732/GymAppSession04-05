using GymSystem.BLL.Services.Classes;
using GymSystem.BLL.Services.Interfaces;
using GymSystem.BLL.VeiwModels.MemberVeiwModels;
using GymSystem.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;

namespace MVCSession04.Controllers
{
    public class MemberController : Controller
    {
        /*
        3ayz al Action bta3t controller tnade 3la al Service aly bt get all members 
        fa h7tag al Services bta3t al Member = hnade 3la IMemberService bel Debendancy Injection 
        w lazm a7dr mno object fel DI Container 34an a3rf ast5dmo hna : 
        -  builder.Services.AddScoped<IMemberServices, MemberServices>();
        wbd2 ab3t al Service ll Index Action (get all members)
        */
        private readonly IMemberServices memberServices;
        public MemberController(IMemberServices memberServices)
        {
            this.memberServices = memberServices;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            //ViewBag.Hamada = "Hello Youssab";
            //ViewData["num"] = 15;

            // get all members from services in BLL (al Controller byt3aml m3 services bs m4 7aga tanya)
            var members = await memberServices.GetAllMembersAsync(ct);
            return View(members);
        }

        [HttpGet] // al Browser hy Get mne data 34an y3rdha fel Page 34n kda [HttpGet] .. lakn lw [HttpPost] -> al Browser y post data fa ana a5odha w a3mlha save fel Database
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task <IActionResult> CreateMember(CreateMemberViewModel model , CancellationToken ct)
        {
            // hta5od al Data aly gya mn al HTML From + save it 
            // use Service -> CreateMember() 34an a save al data aly gyale mn al from de = a7otha fel database 

            // make Validations 
            if (!ModelState.IsValid) return View(nameof(Create), model); // y3ne lw al model da feh ay 8lt wna bd5l input .. msln sbt input fady aw ktbt string bdl int = rg3o 3la al create() y3ne 3la al html page al 5asa bel form 34an ysgl tany + model de y3ne lw kan d5l bynat abl kda y7slha save w mydtr4 y3mlha mn awl wgdid


           var Result = await memberServices.CreateMemberAsync(model, ct); // a3ml save ll member inside database 3n tri2 service bt3ml da ana kont 3amlha abl kda 

            if (Result)
                TempData["Success"] = "Member Created Sucessfully";
            else
                TempData["Failed"] = "Faild to Create member";

            return RedirectToAction(nameof(Index)); // rg3ne 3la sf7t al Index 

            /*
              note : 
              al photo is requird bs fa hro7 3nd al member a5liha optional ? 
              w3ml Migration tane 34an mt3ml4 error m3aya 
             */
        }

        #region HTML FORM and  Create() CreateMember() overview 
        /*
         fel Model Binding -> y3ne ana bb3t Data ll Action bta3y aly Mwgid gwa al Controller (Create)
         w 34an ast2bl al Model = Data .. kan 3nde 5 amakn : 
         - Route 
         - Query String 
         - Request Body 
         - Request Header 
         - Html Form -- da aly hnst5dmo 

         fa ana 3aml Fel Html bta3 al Veiw al 5as bel Create (any a create member) .. 3aml <form></form>
         al form de al 7aga aly bt5line a2dr ab3t Data ll Action bta3e hwa <Button Submit = > </Button> (zorar no3o Submit)
         al zorar da lma al form t5ls bya5od al Data aly gwa al form yb3tha ll Action aly gwa al Controller 

        */

        /*
          Al Form Lazm a2olha aktr mn m3loma : 
          <form asp-controller="member" asp-action="CreateMember" method="post">  // in Html 
         
           3mlt kda 34an lma ados 3la zorar al Submit aly fel form .. ya5od al model = data w yb3to ll action aly asmo 
           CreateMember aly gwa al Member Controller 
           
           fa bro7 a3ml al Action CreateMember gwa al Controller bta3e 34an ast2bl feha al Model aly gy mn form al Html 
           wel Action de hyb2a no3ha [HttpPost]

             [HttpPost]
        public async Task <IActionResult> CreateMember(CreateMemberViewModel model)
        {
             return View();
        }
         CreateMemberViewModel ->  btst2bl data gya mn form mn no3 CreateMemberViewModel (nfs al no3 aly fel Create Veiw)
         */

        /*
          Eh b2a aly hy7sl fel Browser ? 
          htft7 al Member Page -> click on Add member button
          hyft7 m3aya al form aly asgl feha byanat al Member name , email .. (al 7gat aly mwgoda fel CreateMemberViewModel)
          3mlt name = youssab w 3mlt add ..
          fa kda al form 3ndha order anha twde al model da gwa Controller al Member 3nd Action CreateMember 
          htla2iha btst2bl 7aga mn no3 CreateMemberViewModel .. w htl2iha 3nd al name = youssab wel ba2i b null 

          tb hya 3rft mnen an al faild aly fel from (name) .. 7tet youssab de tt7t fel name property aly fel CreateMemberViewModel ?? 
          
          = l2n fel Form gwaha : 
          
          <div class="row g-3">
                <div class="col-12 col-md-6">
                    <label class="form-label">Name</label>
                    <input name="Name" type="text" class="form-control" />
                </div>
                <div class="col-12 col-md-6">
                    <label class="form-label">Email</label>
                    <input name="Email" type="text" class="form-control" />
                </div>

          name="Email" ,, name="Name" .. name hya aly bt3ml kda
          name="Email" -> bt map al Email aly byd5ol fel faild bta3t al form -> ll property aly asmha Email aly mwgoda fel CreateMemberViewModel
          name="Name" -> nfs al Klam 

          fa feh TagHelper bst5dmha bdl name= "name" or name = "Email" bt3ml nfs al klam belzbt : 

          <div class="row g-3">
                <div class="col-12 col-md-6">
                    <label class="form-label">Name</label>
                    <input asp-for="Name" type="text" class="form-control" />
                </div>
                <div class="col-12 col-md-6">
                    <label class="form-label">Email</label>
                    <input asp-for="Email" class="form-control" />
                </div>
          
         asp-for="Name" ,,  asp-for="Email" -> hwa da al tag helper 
         kman fel meza an al asp-for= "" bt3rf type al property 3la 7sb al property de mdeha type eh fel CreateMemberViewModel
         fa momken ams7 5als type="text" aw ay type gmbha fel HTml Code (ms7t aly fel Email hna 34an tfhm asdy )
        =============================================================================================================
         5lst al Member info (al html form al 5asa bel member .. aly b7ot kol feild osadha al Property btat3ha ) 
         a3ml nfs al Klam fel Health Record form : 

          <div class="row g-3">
                <div class="col-12 col-md-6">
                    <label class="form-label">Height</label>
                    <input  name="Height" class="form-control" />
                </div>

                <div class="col-12 col-md-6">
                    <label class="form-label">Weight</label>
                    <input name="Weight" class="form-control" />
                </div>
          
          n5leha : 
          
            <div class="col-12 col-md-6">
                    <label class="form-label">Height</label>
                    <input asp-for="HealthRecordViewModel.Height" class="form-control" />
                </div>

                <div class="col-12 col-md-6">
                    <label class="form-label">Weight</label>
                    <input asp-for="HealthRecordViewModel.Weight" class="form-control" />
                </div>

         feh kman tag Helper mohem bst5dmo fel HTMl : 
          
          <div class="col-12 col-md-6">
                    <label class="form-label">Gender</label>
                    <select asp-for="Gender" class="form-select">
                        <option value="">-- Select Gender --</option>
                        <option value="Male">Male</option>
                        <option value="Female">Female</option>
                    </select>
                </div>

         into : 

           <div class="col-12 col-md-6">
                    <label class="form-label">Gender</label>
                    <select asp-for="Gender" class="form-select" asp-items="Html.GetEnumSelectList<Gender>()">
                        <option value="">-- Select Gender --</option>
                    </select>
                </div>

         asp-items="Html.GetEnumSelectList<>() -> 34an m3ml4 7aga static tlama ana 3amlha Enum fa lw 7bet y3ne 
         adif kym gdida fel Enum bta3e al Mwdo3 yb2a more Flixable 
         
         */

        /*
          eh aly hy7sl kda b3d ma zbtt al Form bta3te ? 
          = hd5l kol al data fel failds => y assigend fel Property bta3t al CreateMemberViewModel
          wlma ados zorar al Submet -> al model bel data aly feh htro7 ll Controller = member action = CreateMember => yt5zn feh al data de 

         yb2a kda ana 3mlt Action Create() no3o get -> 34an a return veiw ll user feh al Html Form page y4ofha w ysgl feha bynat 
         w3mlt action tany asmo CreateMember() no3o post -> 34an lma al Clint ysgl al bynat tgily tany mn al form into action w ttsgl fel data base b3d kda 
          
         */
        #endregion

        #region Make an Error Message in HTMl Form 
        /*
          lw d5lt information 8lt kda kda fel form fa al CreateMember() ana 3amlha Validation = htrg3ne 3la al Create() veiw
          bs m4 bayn ay message for invalid input tban ll user y3ne 
          ana 3ayz any lma afwt msl faild = y2oli faild is requird .. 7aga t3rfne an feh 8lt wna bd5l bynat al model 

          using Tag Helper : 

          before :
         <div class="row g-3">
                <div class="col-12 col-md-6">
                    <label class="form-label">Name</label>
                    <input asp-for="Name"  class="form-control" />
                </div>
                <div class="col-12 col-md-6">
                    <label class="form-label">Email</label>
                    <input asp-for="Email"  class="form-control" />
                </div>
          
        after: 
         <div class="col-12 col-md-6">
                    <label class="form-label">Name</label>
                    <input asp-for="Name"  class="form-control" />
                    <span asp-validation-for="Name" class="text-danger"></span>
                </div>
                <div class="col-12 col-md-6">
                    <label class="form-label">Email</label>
                    <input asp-for="Email"  class="form-control" />
                    <span asp-validation-for="Email" class="text-danger"></span>
                </div>
          
        <span asp-validation-for=" " -> b7ot gwah asm al Property aly mwgoda fel model (CreateMemberViewModel)
         fa y4of al Data Annotation aly 3la al Property de .. msln al name ana 3ardlo f 7alt al error = errorMessage 
         fa doro ano y4of al property w ynfz al Data Annotation aly anta 3amlha 3leha 

         fa yzhr m3ak lw md5l input 8lt = error message tfhm al Client y3ml eh b3d kda 

         */
        #endregion

        [HttpGet]
        public async Task<IActionResult> MemberDetails(int id, CancellationToken ct)
        {
            var Member = await memberServices.GetMemberDetailsAsync(id, ct); // get member 
            // check if member is exist asln wla la 
            if (Member is null)
            {
                ViewData["ErrorMessage"] = "Member not Found";
                return RedirectToAction(nameof(Index));
                
            }
            return View(Member);
        }

        [HttpGet]
        public async Task<IActionResult> HealthRecordDetails(int id, CancellationToken ct)
        {
            var HealtRecord = await memberServices.GetMemberHealthRecordAsync(id , ct);
            if (HealtRecord is null)
            {
                ViewData["ErrorMessage"] = "Health Record of Member Not Found";
                return RedirectToAction(nameof(Index)); 
            }
            return View(HealtRecord);
        }

        [HttpGet]
        public async Task<IActionResult> EditMember(int id , CancellationToken ct)
        {
            var Member = await memberServices.GetMemberToUpdateAsync(id, ct);

            if (Member is null)
            {
                TempData["ErrorMessage"] = "Session Can Not Be Edit , Its Not Found";
                return RedirectToAction(nameof(Index));
            }
           
            return View(Member);
        }

        [HttpPost]
        public async Task<IActionResult> EditMember(int id, MemberToUpdateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                
                return View(model);
            }
            // lw tmam ast2bl al ViewModel w a5zno Ka model in database
            var Result = await memberServices.UpdateMemberAsync(id, model, ct);

            if (Result.Succsses)
            {
                TempData["SuccessMessage"] = "Member Updated Successfuly";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = Result.Error;

            
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            
            var Member = await memberServices.GetMemberById(id, ct); 

            // Validations 
            if (Member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(Member);

        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await memberServices.RemoveMemberAsync(id, ct); 

            TempData[result.Succsses ? "SuccessMessage" : "ErrorMessage"] = result.Succsses ? "Session Deleted Successfuly" : result.Error;
            return RedirectToAction(nameof(Index));
        }
    }
}
