using GymSystem.BLL.Services.Classes;
using GymSystem.BLL.Services.Interfaces;
using GymSystem.BLL.Utilities;
using GymSystem.DAL.Contexts;
using GymSystem.DAL.Repositories.Classes;
using GymSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MVCSession04
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            #region Dependancy Injection 
            // to make object from class inside certin interface 
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();

            //builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>)); // 34an hst5dm obj mn al Unit Of Work 
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            // to make object from Context 
            builder.Services.AddDbContext<GymDbContext>(Options =>
            {
                Options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            // make object with IMemberServices 
            builder.Services.AddScoped<IMemberServices, MemberServices>();

            // make object with IPlanServices 
            builder.Services.AddScoped<IPlanServices, PlanServices>();

            // make object from AutoMapper 
            builder.Services.AddAutoMapper(m => m.AddProfile(new MappingProfile()));

            // Make Object from ISessionService
            builder.Services.AddScoped<ISessionService, SessionServices>();

            // make Object from ITrainerService
            builder.Services.AddScoped<ITrainerServices, TrainerServices>();

            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            #endregion



            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();

            #region Member Index Action + Veiw 
            /*
              Intro of member page : 
              feh zorar add + table feh bynat kza member m3 b3d 
             
              1 - add MemberController -> Member Controller (4ar7 7gat gwah)

              2 - make veiw to index action inside MemberController 
                 @model IEnumerable<MemberViewModel> -> inside al veiw 
                 34an al service bta3t GetAllMembersAsync bt return IEnumreble<MemberViewModel>
              wel flow asln 
              al browser yb3t request ll Controller (get all members) 
              fa al controller y3ml 7agten -> 1 - yklm al service aly bt get all members 
                                              2 - y return al result aly gya mn al service de ll veiw 

              3 - Copy Past veiw Html Page insnide Index Veiw 

              4 - n3ml C# code inside Veiw as anna bn handle al logic bta3 al Veiw nfso 
                  fel Comments wad7 kol 7aga 3mltha bel Logic gwa al Veiw 

              5 - 3mlt al nav bar lma ados 3leh ywdene 3la Controller = member Action = index 
                 <a class="nav-link  px-3 py-2 mx-2 fw-bolder fs-5" aria-current="page" asp-controller="Member" asp-action="Index">Members</a>

              6 - 3mlt add l member fel Database b3d kda git abos l2ito atdaf 3ndy fel Page 
                  bs ana 3ayz lma ados 3la Button al AddMember hwa aly ydifo + y3rdo fel table brdo bdl ma bdifo Maually in database.
             */
            #endregion

            #region Creat Actions + Veiw 

            #region Intro
            /*
              h3ml Action gdid fel Controller bta3 al Member asmo Create 
              al Hdf any lma a3ml Creat l member yft7li Veiw gdida Asgl feha byanat al Member 
              al veiw da hwa member fady .. y3ne object fady mfho4 data 

              note : 
              al veiw bta3 al Add Memeber da feh Two Taps 
              tab -> for Display member info 
              tab -> for Display HealthRecord Info 
              fa dol m4 two Object (object for member and other for Health recode = l2) .. homa al atnen nfs al model = member (aft7 al CreateMemberViewModel ) hwa da aly a5od mno al Data bta3t al Veiw bta3e 
              y3ne ro7t ay tab mn al Two tab = homa nfs al Model -> CreateMemberViewModel
              
              f a5r al Page -> bdos 3la zorar al Add fa y dif al member fel Database 
             */
            #endregion

            #region Steps In Project 
            /*
              1 - inside Member Controller -> make new Action Create 
              2 - make Veiw For Create Action 
              3 - Copy and Paste Veiw inside Create View al 5asa bel MemberController 

              ba2i al 4r7 kolo fel MemberController... 
             */
            #endregion

            #endregion

            #region Client-Side Validation 

            #region Intro
            /*
                  al mo4kla eh ... 
                  lma tmla al form tbi3e ank fel a5r btdos 3la button al submet fa al data (model) aly kant fel form tro7
                  l action CreateMemeber() aly gwa al member Controller 
                  tb afrd 7d bystzrf w bydos 3la zorar al Submit mn 8ir ma ymla al form de 
                  kda hwa kol mra byb3t request ll controller bta3y 3la function CreateMemeber() wda 8lt 3la al server 
                 */
            #endregion

            #region Sloution 
            /*
              ank t3ml Front end Validation abl ma al request yro7 asln ll BackEnd -> (Client-Side Validation )
              yt2kd an kol al feilds fel form tmam bt722 al Validation -> s3tha yb3t al Request ll server 34an n5zn al model aly gy mn al form da fel database 
              
             */
            #endregion

            #region How It Work 
            /*
              fel WWWroot -> Js Folder -> 3ndk Jquery.validate.min.js , Jquery.validate.unobtrusive.min.js
              dol two liberaries fehom Validation ll front end .. y3mlo Check al awl 3la al inputs aly da5la 
              al form abl ma t3l request ll Back end .. tb ast5dmhom azay ? 

              wrong way : 
              any a3mlhom drag and fel Rezor Veiw aly ana 3ayz a3mlo Validation zy Create Veiw
              l2n al two files dol by2ro mn bootstrap.bundle.min.js (w da mwgod fel layout) t7t al @renderbody 
              w anta lma bt run al body by4t8l al awl .. aly feh al two files dol abl al bootstrap file da .. 34an kda m4 2ary

              correct way : 
              ank t7ot al two files dol fel Layout View t7t al bootstrap.bundle.min.js 3ltol 34an lma y run 
              y2ra hwa al awl b3d kda al two files y2ro .. bs still feh mo4kla : 

              an ana kda kol al validations hst5dmha m3 kol al veiws l2n al 3 files bto3 al Validation mwgoden fel Layout Veiw
              fa feh veiws zy al index .. ll3rd bs fa kda hya 3ndha valdation zyada .. y3ne 7mlt 3la al Browser bta3e 7ml 
              bs hn4of 7lha lsa al region al gy.. 
              
              hyb2o kda fel LayoutVeiw : 
              
              <script src="~/js/bootstrap.bundle.min.js"></script>
              <script src="~/js/jquery.validate.min.js"></script>
              <script src="~/js/jquery.validate.unobtrusive.min.js"></script>

              note : al 3 files bto3 al front-end Validation dol => y4t8lo m3 al Rezor Veiws gwahom y3ne 
             */
            #endregion

            #endregion

            #region Render Section 

            #region Wrong Solution 
            /*
                  msln ana 3ayz a5li al Validations de fel Create Veiw bs : 
                  fa al 7l : 

                  - gwa al Create Veiw a3ml section b asm mo3yn gwah al 2 files bto3 al Validation 

                @section ValidationScripts
                {
                <script src="~/js/jquery.validate.min.js"></script>
                <script src="~/js/jquery.validate.unobtrusive.min.js"></script>
                }

                - wb3den fel Layout Veiw t7t al file al Bootstarp aly lazem y4t8l abl 2 files al Jquery:
                  @RenderSection("ValidationScripts", required : false)

                 b7ot asm al section aly mwgod fel Layout aly 3ayz a3mlha Validation 
                  required : false -> y3ne m4 kol al veiws must y7slha validation (aly 3ndhom section only)

                 bs al 7l da mo4klto al tkrar 
                 an lw 3ndy 20 veiw 3ayz a3ml 3lehom validation .. hdtr akrr goz2 al Section da 20 mara 

                 */
            #endregion

            #region Correct Solution 
            /*
              m7tag agm3 7aga tgm3 al Script de m3 b3dha -> w gwa al section andhlha mra wa7da w5las 
              hn3ml 7aga asmha "Partial veiw"

              1 - create veiw in Shared Folder -> and select (checkbox -> paratil veiw) 
                  w smeh _ValidationScripts msln 

              2 - 7ot gwah al 2 validation files gwah 
              
              3 - htige 3nd al veiw aly 3ayz t3mlo Validation wtnady 3la al Partial veiw da 

              @section ValidationScripts
                {
                  <partial name="_ValidationScript" />
                }

              4 - w fel Layout veiw : 
               <script src="~/js/bootstrap.bundle.min.js"></script>
               <script src="~/js/jquery.validate.min.js"></script>
              <script src="~/js/jquery.validate.unobtrusive.min.js"></script>
              @RenderSection("ValidationScripts", required : false)

              what is flow ? 
             -> al layout hy run hyla2i feh render section asmo ValidationScripts .. hydwr 3la al Veiws aly 3ndha al section da 
             -> hyla2i al Create hy5o4 gwah hyla2ih bynady 3la Partial veiw -> hy5o4 gwah y run al Two Files of Validation 
             */

            /*
              Another use : 
              3ayz a3ml Alert swa2 Correct or wrong f kol al Indexes Pages aly 3ndy fel project 
              
              1 - 3mlt Create l Veiw w 5leto Partial gwa Shared folder -> _AlertBoxScripts 
              2 - 7tet gwah al partial view bta3e 
              3 - get 3nd al Veiw -> Member -> index.cshtml w 3mlt section : 

               @section Scripts
              {
              <partial name="_AlertBoxScripts" />
               }

              4 - fel Layout Veiw : 
             <script src="~/js/bootstrap.bundle.min.js"></script>
             <script src="~/js/jquery.validate.min.js"></script>
            <script src="~/js/jquery.validate.unobtrusive.min.js"></script>
            @RenderSection("ValidationScripts", required : false)
            @RenderSection("Scripts" , required:false) -> da al gdid aly defto bs 

             tb hwa ana kol ma a3ml section armeh fel layout view bel 4kl da 
             @RenderSection("ValidationScripts", required : false)
            @RenderSection("Scripts" , required:false) 

             afrd 3ndy sections ktir 
            = sme kol al sections b asm wa7d => Scripts 
            wel Layout veiw lw7do lma 3la 7sb al @renderBody hy3rf hwa f anhe veiw wbel taly hy5o4 3la al section aly gwah 
             
            kda : 

               @section Scripts
              {
              <partial name="_AlertBoxScripts" />
               }
              
              
               @section Scripts
              {
              <partial name="_ValidationScript" />
               }
             */
            #endregion

            #endregion

            #region VeiwBag - VeiwData - TempData 
            /*
              al fkra an wna bb3t 7aga ll Browser .. fa bb3tha mn 5lal Action gwa Controller bta3e 
              lma btb3t Veiw gwah Model msln aw VeiwModel 
              al fkra b2a an awna bb3t al Model da => ab3t m3ah data aw information zyada fel response aly ray7 ll browser
              tb momken ab3t al info de bkam 4kl ?? 

              - info mn Action -> veiw bta3o 
              - info mn veiw -> veiw tany 
              - info mn Action -> Action 

             fa feh fe calss al Controller aly ana wars mno ll MemberController bta3e 
             VeiwBag
             VeiwData
             TempData
             dol Functions btsa3dne any ab3t info bganb al Model bta3e 
             */

            #region VeiwBag
            /*
              de function awln -> bt ignore al Casting 
              y3ne b3rf Al type bta3ha w2t al RunTime 
              de bst5dmha lma a3ml Display only -> y3ne m4 b5zn 7aga aw mn mkan lmkan 
              kman bt4t8l Based al Current Request (y3ne al request al 7aly) 
              y3ne fnfs al request tlbt index = rndrt mn al action ll veiw bta3 al index in same request 

             tb ast5dmha azay ? 
             btigy 3nd action mo3yna .. msln Index() aly f memberController 
             bktb gwaha -> ViewBag.Hamada = "Hello Youssab";
             bagy 3nd al Veiw bta3 al Index() de (34an a3rd al info de 3ndy fel html page of index() veiw )
             inside Index.cshtml -> <h1>@ViewBag.Hamada</h1>
             
             run -> index page (member/index) feha klmt Hello Youssab 
             */
            #endregion

            #region VeiwData
            /*
              de 3obara 3n Dictionary b2a (48ala key-value pair)
              [string , object] .. string -> key | object -> Value 
              fa hna must ano y require mnk casting lazem y3rf no3 al type eh abl al runtime 34an al values de htb2a mt5zna f Dictionary
              w brdo zy al ViewBag = bt4t8l Per Current Request 

              use from Action to Veiw : 

              btigy 3nd action mo3yna .. msln Index() aly f memberController 
              bktb gwaha -> ViewData["num"] = 15;
              bagy 3nd al Veiw bta3 al Index() de (34an a3rd al info de 3ndy fel html page of index() veiw )
              inside Index.cshtml -> <h1>@ViewData["num"]</h1>

              run -> index page (member/index) feha 15 

              note : momken b2a ast5dm al ViewData de as anha kyma tt5zn f varible gwa al (Index Veiw page )
                     bs 5li balk wna b5znha gwa varibale hydene error lw m7ddt4 al type bta3 al value de (Casting) 
              
              kda : 
              @{
                 int num = (int)ViewData["num"];
                }
            =============================================================
             use from Veiw to Veiw : 
             
             lma b run al App bta3e .. lma bdos 3la al Home (veiw) -> al tab fo2 leha asm sbt 
             dost 3la Member (veiw) -> al tab name nfs al asm brdo sabt 
             dost 3la al plan (veiw) -> nfs al klam 
             
             tb ana 3ayz m3 kol veiw bft7o = al tap aly fo2 tt8ir w tb2a bel name bta3o .. 

             solution : 
             1 - inside Layout veiw -> gwah al title of tab static kda : 
                  <title>Power fitness | Home</title>

              h8irha l kda : 
              <title>Power fitness | @ViewData["Title"]</title>

             2 - h3ml f kol al Veiw pages aly 3nde astd3a2 ll VeiwData de :
              home -> index.cshtml : 
               @{
                ViewData["Title"] = "Home Page";
                }
              
               nfs al klam fel Create.cshtml , Index.cshtml = in member veiw 
               Details.cshtml , index.cshtml = in Plan Veiw 

              kda al tap bta3te btt8ir kol ma bft7 veiw gdid .. w kda ana bt3aml mn veiw (layout) to veiws aly 3nde 
              bel ViewData
             */
            #endregion

            #region TempData 
            /*
              bst5dmha lw 3ayz a render mn action to action 
              (y3ne btween two requests)
              
             - hya dictionrary brdo (key , value) pair 
             - required al Casting 
             - keep lek al data aly anta htb3tha ll next request 

             tb eh aly hy7sl fel awl ? 
             ana 3ayz lma a creat member w asgl bynato -> in member/CreateMember() veiw page 
             y3mle alert swa2 al Create da success or Fail -> f member/index() view page 

             tb al donya htm4e azay ? 
             = fkrt al temp any a2dr ab3t 7aga mn action to action 
             wna 3ndy CreateMember() bt redirect fel a5r ll member/index() 
             
              fa ana h3ml TempData a5zn gwah al Model aly hygily mn al form da 
              w ab3to l action tanya bel temp data -> aly hya index() aly m3mol 3leha redirect 

              kda index() action asb7 3ndha al model (lw hwa success in validation or faild in validation)
              fa ana kda m3aya al m3loma = ma a4t8l beha fel veiw al 5as bel index action -> index.cshtml 
              w2olo f 7alt al success -> 7ot html code => success (alert yzhr)
              lw feh faild asln wel model m3da4 al validation fa brdo m3ah al m3loma => y3ml html code (alert faild)
               wbkda al Alert zhr fel member/index 
            
               yb2a ana kan 3ndy action feh m3loma -> bstha l action tany -> al action al tany da ast5dmha fel veiw bta3o

             code : 
            MemberController -> createmember() :

             var Result = await memberServices.CreateMemberAsync(model, ct); 

            if (Result)
                TempData["Success"] = "Member Created Sucessfully";
            else
                TempData["Failed"] = "Faild to Create member";

            return RedirectToAction(nameof(Index));
            ======================================================
             MemberController -> Index() => al data b2t hnak fel action 
            ======================================================
            index.Cshtml : 

            @if (TempData["Success"] is not null)
{
    @* Alert Messages *@
    @* Show Success Message if Member is Created Successfully *@
    
            <div id="Alert" class="alert alert-success alert-dismissible fade show">
            <i class="bi bi-check-circle-fill me-2"></i>
             @TempData["Success"]
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    </div>
} 
else if (TempData["Failed"] is not null)
{
    @* Show Error Message if Member Failed To Create *@
    
             <div id="Alert" class="alert alert-danger alert-dismissible fade show">
            <i class="bi bi-exclamation-triangle-fill me-2"></i>
             @TempData["Failed"]
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </div>
        
}
             */
            #endregion

            #endregion

            #region Member Details & Health Record Details 
            /*
              3ayzen n3ml member Details (aly hwa lma ndos member -> 3 no2t -> veiw data = tzhr card feha data of member)
              1 - in memberController -> make Action no3ha get asmha MemberDatails 
                  no3ha get 34an al Browser ba3t request w 3ayz mne ab3tlo member fel veiw w hwa rag3 fel response 
             
              2 - make veiw to action MemberDatails -> right click -> razor veiw (not Patrial)

              3 - copy paste al Veiw in MemberDetails.cshtml 
            =================================================================
            3ayzen n3ml nfs al Klam fel Health Record (aly hwa lma ndos member -> 3 no2t -> veiw Health record data = tzhr card feha data of member Health record)
             
            1 -  in memberController -> make Action no3ha get asmha HealthRecordDetails 

            2 - make veiw to action MemberDatails -> right click -> razor veiw (not Patrial)

            3 - copy paste al Veiw in HealthRecordDetails.cshtml 
             */
            #endregion

            #region Unit Of Work 

            #region The Problem 
            /*
              ank f Class al Member Services anta mst5dm fel class al wa7d repositories ktir awi w da m4 clean 
              anta kda m5li al Service de leha aktr mn Md5l ll Database 
              kman anta 3aml 3mlyt 5l2 obj mn al repo inside Service 
              kman lw 3ndk repo m3mol m5sos l model mo3yn = htdtr t3ml gwah function al SaveChanges() .. s3tha al Function de 3la mostwa kol al Repos hyb2a leha tkrar 
              (mra ll Generic repo - mra ll Spesific Repo)
             */
            #endregion

            #region Solution 
            /*
              ana 3ayz alm kol al Repos de f mkan wa7d .. k2n m3aya anabib mya ktir w 3ayz agm3hom f anboba wa7da 
              b7is an al Database ykon leha md5l wa7d bs .. mykon4 3ndy alot of repos 

              fa hn3ml da 3n tri2 pattern asmo Unit Of Work 
              note .. al quries m3mola gwa al Repos kda kda fa m4 hagy gnb al mwdo3 da 

              al flow
              al service class hytklm m3 al Unit Of Work w mn gwa al Unit Of Work atkm m3 al Repos aly ana 3ayzha 
              y3ne al unit of work b3ml gwaha al repos bta3te .. lw 3ndk 20 entity = 20 repo inside Unit Of Work 
              
              unit of work de layer zyada ben al Service layer (BBL) wel (DAl) 

             */
            #endregion

            #region Advantage of Unit Of work 
            /*
              one injection .. an al server btt3aml m3 object wa7d mn al Unit Of Work 
              bdl ma kant btt3aml m3 N of Objects mn al repos 
             */
            #endregion

            #region DisAdvantage of Unit Of Work 
            /*
               mo4ktl al Unit Of Work hya al Abstraction Layer : 
              an 34an al request ywsl odamo tri2 twil 
              yro7 ll Controller -> Service -> Unit Of Work -> Repo -> Database 

              kman mn dmn al M4akl : 
              tightly Coupling 
              an al Unit of work al repos aly gwaha btklm Context wa7d 
              tb 3ayz aklm context gdid = a3ml unit of work gdid 
             */
            #endregion

            #region How To Implement 
            /*
              in DAl -> Repositories -> Interfaces 
              1 - make interface -> IUnitOfWork 
                  3mlt gwah dynamic function (4r7 gwa) + function l saveChanges() 

              
               DAl -> Repositories -> Classes 
               2 - Make Class UnitOfWork -> to implemnt function inside IUnitOfWork interface 
                   w astd3e object mn al Context gwah bel Dependancy Injection 
                   l2ni hst5dm al Context wna b implemnt function al SaveChanges() 
                   kman 4a47 funtion al tanya gwa al Class() 

               3 - b3d ma a3ml implemntation l Unit of work class 
                   agi 3nd al MemberService Class = ams7 kol al obj bta3t al repos aly 3mltha bel Dependancy inj
                   w7ot obj bs mn al Unit Of work 

               4 - agry 3la al Container fel program aghzo 34an yro7 ll memberservice 
              
             */
            #endregion

            #endregion

            #region Session5 - Session Index Service interface - VeiwModel 
            /*
              3ayz a getAll sessions fel Index Page al 5asa bel Session/Index page 
              
              1 - in BLL -> Interface -> ISessionService .. bs hagy a3ml al Signature of function t return VeiwModel 5as bl session .. wna lsa m3mltho4
              2 - BLL -> VeiwModel -> Make new folder -> SeesionViewModels
              3 - make Class inside SeesionViewModels -> SessionViewModel (for show bs al Data aly gwa la veiwmodel da)
                  (Copy Paste gahez ll ViewModel da)

                 b3d kda aro7 ll Interface b2a a7ot al Veiw model bat3i (SessionVeiwModel)
             */
            #endregion

            #region Session05 - Index Service Implemntation 
            /*
              4 - hro7 a3ml Class asmo SessionService : ISessionServices 
              5 - Call IUnitOfWork bel Dependancy injection inside class 34an a3ml Implemntation ll service 

              6 - make spasefic repo for session (4r7t leh gwa function GetAllSessions() inside sessionService)
                  bage 3nd al reposirory folder -> intreface folder ->ISessionRepository 
                  ISessionRepository :IGenericRepository<Session> .. w3ml gwah al function aly 5asa b logic mo3yn fel session m4 mwgoda fel generic repo (CRUD)
              
              7 - a3ml b2a Class by Implemnt ISessionRepository 34an a3ml al logic bta3 al Functions -> asmo SessionRepository
                  
              8 - fel SessionRepository implemnt Obj of Context in this Ctor by Dependancy Injection 34an yklm al database bel models aly feh 
                  (al repo 3ayz tklm al Database 3ady 34an ygib mnha data yst5dmha fel logic)

              9 - tlma 3mlt Spasific repo = armeh fel IUnit Of work : 
                  public ISessionRepository sessionRepository { get; }

              10 - atl3 3la Class al UnitOfWork 34an i implemnt al repo al gdid aly gwa al Interface 34an 
                   lma anady 3la al UnitOfWork a2dr ast5dmo 

              11 - b3d kda a5l2 object mn al SessionRepository da fel Ctor bta3 al UnitOfWork 34an whwa by5l2 obj mn 
                   al unitOfWork aly gwah kol al repos = yb2a m3ah kman object mn al SessionRepository y2dr ysy5dmo : 
                 - sessionRepository = new SessionRepository(context);

              12 - nigy b2a ll SessionService Class b3d ma 7drna al Spesific repo 34an nst5dmo gwah : 
                   (hklm al Spesific repo da bel UnitOfWork l2ny rmeto feh + 5las kol al services b2t tt3aml m3 al UnitOfWork fkt)
              
             */
            #endregion

            #region Session05 - AutoMapper 

            #region Intro
            /*
                  de tri2a mwgoda 34an fel Service lma a7wl mn Model -> VeiwModel 
                  fa ana bdtr agy a manual mapp each property b2dya .. tb afrd feh 50 property ?? 
                  m4 hfdl a3ml Id = (entity that mapped to).Id whkza ..
                  fa ana 3ayz al CLR hwa aly y3ml Automatic mapping 

                  fa feh Backage ana bnzlha w b2olo 5od al Type kza w type kza w 7wlhomli w momken a3ks mbenhom 3ady 
                  al Package => AutoMapper 
                  used it when Model has Huge No Of Properties 
                  lw 3ndy 2olil m4 lazem ast5dm al Package de 

                  al Package de 3ibha anha ht2ll al Performance 4wya l2nha bt5l2 object menha mn Classes tanya 
                 */
            #endregion

            #region steps 
            /*
              1- in BLL -> Dependances -> Nuget Backage Manger -> browse -> AutoMapper (Last Version)
              2- bage 3nd al Class Service aly hst5dm feh al AutoMapper -> SessionService 
                 w bel dependancy Injection gwa al Ctor bta3o = h5l2 object mn al Mapper da 

              3 - lma ktbt fel Ctor bta3 al Sessionservice -> IMapper mapper .. da kda interface 
                   tb fen al Object bta3o asln aly hbasih ll Ctor bta3 al SessionService ..fa 22dr ast5dm al AutoMapper ? 

                  2lk al obj da 3obara 3n Class Configuration .. feh b2ol al Configrations ht7sl azay 
                  config y3ne h7wl from -> to ... h7wl session model into ViewModel 
                  whkza lw 3ndy Configurations tanya 

                  tb 34an a3ml Object ytnada 3leh Externally = DI Container .. tb aktb feh eh 34an aghz al Object? 
                  =  builder.Services.AddAutoMapper(m => m.AddProfile());

                 hna b2olo an feh Function gahza ll Auto Mapper asmha AddAutoMapper 
                 bta5od mne obj bta3 al Mapper = aly hwa Class Configration aly gwah al T7wilat from -> to 
                 tb hwa fen ?? 
               
              4 - in BLL -> Add new Folder -> Utilities
              5 - gwah a3ml al Class figuration -> MappingProfile : Profile
              6 - a3ml gwah al Configurations .. session -> sessionVeiwModel .. w lw 3ayz adif Config 3ady zwd 3la models w veiwmodels tanya
              7 - basy al Class Conf as object ll AddProfile aly mstnyah ->  builder.Services.AddAutoMapper(m => m.AddProfile(new MappingProfile()));
              
              8 - a3ml ll MappingPropfile da Implement. (4r7t gwah 7gat mohma)
              
              9 - a3ml al controller b2a -> SessionController
              10 - fel Ctor bta3o astdm object mn al SessionService (Dependancy Injection) .. bs ro7 fel DI container fel program a3ml object mno l2no m4 mt7dr 
                 :  builder.Services.AddScoped<ISessionService, SessionServices>();

              11 - ast5dm fel index() ank t get all Sessions w tbasiha fel View bta3 al Index 
              12 - Create view to index Action 34an a3rd feha al all Sessions aly gbtha mn al Service 
             */
            #endregion

            #endregion

            #region Session05 - Create Session 

            #region Intro 
            /*
                 Action al Create hykon 3obara 3n Veiw feh Form tsgl feha bynat al Session 
                 bs fel Form da feh faild y5os al Trainer w faild kman y5os al Category .. bel 2dafa l bynat al session 3ady 

                  3ayz a select 7aga Fel DataBase ka table (ll trainer - Category) 
                  y3ne faild al trainer a selsct mno 7gat .. y3ne faield feh shm lt7t kda gwah kza a5tyar .. nfs al klam fel Category 
                  y3ne htgib mn al Database ka table w trmi fel faild list bta3 al Trainer + Category mn al a5r 

                */
            #endregion

            #region Steps 
            /*
              1 - Create ViewModel ll Create -> CreateSessionVeiwModel (hwa gahz Copy Paste)
                  Bll -> ViewModels -> w create al Class 

              2 - h4t8l 3la al Service al 5asa bel Create Sessions 
                  - ISessionService -> make function
                  - sessionService class -> a3mlha Implemntation 
                  - 3mlt fel Service AutoMapper ->  var Session = mapper.Map<CreateSessionViewModel, Session>(model);
                    yb2a lazem aro7 ll Config Class aly fel Utilites w2olo 3la al T7wila de 

               3 - b3d ma 5lst al Service Atl3 3la Al SessionController 34an ynady 3la al Service 
                   make Function Create() 
                   n3mlha View() 
              
               4 - abl ma a3ml al Veiw bat3 al Create() .. feh mo4klten aly kano fel intro 
                   3ndy Faild for Trainer feh button list fel a5r al Trainers 
                   nfs al Klam fel Category .. fa ana al mfrod a select al Trainers wel Categoryes mn al table bta3hom fel Database .. w23rdhom fel View 

                   fa h3ml Two Services y3mlo al Klam da : 
                   in ISessionService -> Create two Functions 

                    public Task<IEnumerable<>> GetTrainersForDropDownAsync(CancellationToken ct = default);
                    public Task<IEnumerable<>> GetCategoryForDropDownAsync(CancellationToken ct = default);
                
                    al fkra an al two functions dol myrg3o4 model zy Trainer , Category 
                    bl yrg3o ViewModel l2ne h3rd 7aga mo3yna fel DropDownList whya al (Name) bs m4 al Model Kolo 

                    fa hro7 a3ml Create l two ViewModels 
                    CategorySelectViewModel and TrainerSelectViewModel
                  -  wro7 a7othom fel ISessionService
                  -  b3d kda a3mlhom Implemnt -> SessionService Class

                  - 34an h3ml Map mn model -> VeiwModel fa hro7 ll auto mapper a3ml kda 
                    kda 7drt two VeiwModel fehom (Id , name) 34an a7thom fel Trainer Faild aly hwa 3obara 3n Drop Dawn List kzalk al Category
                    

               5 - hrg3 ll SessionController f action al Create .. 3ayz abasilo information al two veiwmodels dol 
                  - fa h3ml Private Function ta5od mne al VeiwModels dol 3la hy2t VeiwBag (monasba ll 3rd + dont need to Casting)
                    wh7ot fha Two VeiwModels gwa al ViewBag .. wnady 3leha fel Create() 
               note : 4ar7 7gat fel SessionController mohma 
               
               6 - a7ot al create View Copy paste 
              
               kda anta 7let fkrt al Trainer + Category Faild with DropDown List .. gbthom mn al Database w 3rdthom fel List 
               kol da f action al Create() note : de kda no3ha [HttpGet] l2ne b3rd fel browser data s

               7 - h3ml Create() fel SessionContoller bs for Post [HttpPost] .. 34an a5od ViewModel mn al Browser 
                   w5zno 3nde fel Database 
             */
            #endregion

            #endregion

            #region Session05 - Result Pattern 

            #region Intro
            /*
                 da pattern b hndel beh al logical Errors aly gwa al Service 3nde 
                 w rag3a b response ll Controller 34an ywdeha ll Browser 
                 y3ne m4 b handel al user errors wla al Exeptions l2 (Logical errors)
                 zy msln Start date b3d end date .. al trainer msln m4 2ary 3nde .. fa bhndl el errors de b7is tkon wad7a 
                */
            #endregion

            #region How To make it 
            /*
              1 - in BLL h3ml Folder gdid -> Common 
              2 - h3ml Gwah Class asmo Result -> wb3den a7wlo l record (m4 fahem leh bs by2ol asr3 ka performance + al class mfho4 logic ktir)
              3 - ctor al Record bya5od mne : 
                  bool Sucess , String? ErrorMessage = null , ResultStatus (w da Enum) bybynlk 7alt al result bta3tk
            
              4 - hnktb gwa al Record da eh ?? 
                  b3ml Functions static .. bt return nfs al type bta3 al Record => Result .. w hn3rf leh 

              5 - b3d ma 3mlt al Class Record da ->  re-factor al ISessionService 
                   public Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct);
                   into 
                    public Task<Result> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct);

              6 - agy 3nd al SessionService 
                  wbdl al Type bta3 al CreateSessionAsync => Result bdl Bool 
                  34an abdl kol al return false de (return m4 mfhom) => return ll error logic mfhom (al functions aly gwa al Result Class)

              7 - aro7 3nd al SessionController 
              if (Result)  // Error   =>  if (Result.Success) // No Error 
            {
                TempData["SuccessMessage"] = "Session Created Successfully";
                return RedirectToAction(nameof(Index)); // y3ne al Session Created tmam w htzhr fel Session/Index
            }

              yb2a ana kda fel veiw hnak hyzhrly error message kol mra b4kl mo5tlf 
              w da byshl 3lya 7ta lw galy error s3at m4 bb2a 3arf mn anhe Controller fa al Logical error messages aly b3mlha de bt3rfne al error gy mnen

              al errors de btzhrle fel browser .. y3ne msln wna b create session .. 7tet start date fm3ad b3d al end date fa da error 
              wna m7dr fel Result Class error message tzhr lw 3mlt al 7rka de... fa agy adif f3ln start date fm3ad b3d al end date = ydene error message .. fa a3rf al error fen 
              w hkza fel ba2i .. bghz error message m5sosa l7tt ana 4akk anha htdrb mne error .. 34an lma tdrb = a3rf mkanha fen belzbt de al 5olasa bta3t al Result Pattern
             */
            #endregion

            #endregion

            #region Session05 - Session Detailes 
            /*
              1 - In IsessionService -> zwd Function (GetSessionByIdAsync)
              2 - a3mlha Implemnt in SessionService Class 
              3 - in SessionController -> Make Action Detailes 
              4 - Create Veiw to Detailes action 
              5 - Copy Past al HTml Code Page to Detials Veiw 
             */
            #endregion

            #region Session05 - Update Session 
            /*
              1 - h3ml ViewModel Gahez l 3mlyt Update Session 
              2- h3ml service gdida fel ISessionService -> GetSessionToUpdateAsync() ((w de Function 5asa bel Get))
              3 - h3mlha Implemnt f class la SessionService 
                - wna b3ml Implemnt h7wl model l veiw model -> fa htl3 3la al Profiler aly fel Utilites w7ot al Class Config bta3e 

              4 - in ISessionService h3ml Service gdida b2a (((for Post)) -> UpdateSessionAsync()
              5 - h3mlha Implemnt f class la SessionService 
              6 - SessionController -> h3ml Action asmha Edit and implemnt it (mra as HttpGet and HttpPost)
              7 - make to this Edit action an Veiw 
              8 - Copy Paste al Veiw 
             */
            #endregion

            #region Session05 - Delete Session 
            /*
              1 - In ISessionService make Service -> RemoveSessionAsync()
              2 - implemnt al Service inside SessionService Class 
              3 - SessionController -> Make Action Delete() and Implement it 
              4 - arg3 ll ISessionService to make Service -> GetSessionById() 
              5 - a3mlha Implemntation in SessionService class 
              6 - hrg3 ll SessionController gwa al Delete() hst5dm GetSessionById() service .. 34an kda 3mltha 
              7 - make View To Delete Action 

              3ayz a3ml al Action bta3 al Post .. 34an al ViewModel Aly gyle ast2blo as ano model w ams7o mn 3nde fel database 
              
              8 - in SessionController make a new Post Action -> DeleteConfirmed()
             */
            #endregion

            #region Session06 Plan Seeding 

            #region Intro 
            /*
                  Fkrt al Data Seeding 7agten : 
                  awl 7aga an yb2a 3ndk Json File feh al Data bta3t msln al Plan 
                  byb2a feh al Property as key .. wel Data nfsha as value 
                  w b7tag al Json file da 34an lma aslm al Project f 7alt al Proudation yb2a 3la a5r wd3 5als m4 lsa hyd5l al Data mn al awl 

                  tany 7aga al Migration : 
                  any lma a3ml al Tables bta3te w aghz al Models w agy a3ml migration 
                  fa bage 3nd al Backage Manger Console b3ml Add migration 
                  bs m4 h3ml b2a (Update-database) bnfse .. ana h5li al user lma y run al app => al Migrations + Data seed ttm 
                  y3ne h8ir Behavior al Migration mn al a5r w hn3rf azay 

                 
                 */
            #endregion

            #region What is the result ? 
            /*
               fa al Result bta3t al Mwdo3 ank bdl ma kont b3ml al migration bel Backage Manger Console 
                   - initial migration , update-database .. w b3d kda y3mlk al tables fadya .. b3d kda anta t3ml seed bnfsk 
                     3n tri2 ank t add direct fel Data base or t3ml Create Page t create plan msln tsgl data w t5znha b3d kda 

                   l2 ... ana 3ayz lma a3ml run ll app => y3ml migration => fa y5l2 al tables btat3e + y3ml seed b data 
                   ll tables de 3n tri2 al Json file aly gwah al Data bta3te .. w yb2a kda ana ast8net 3n al Backage Manger Console + manual seed
                   w 5let al User awl ma y3ml run ==> al server y2om -> y create al tables bta3t al Database -> y7ot gwaha data 
                   w kol da b dost zorar run 
             */
            #endregion

            #region How To make Data Seed in Project ? 

            #endregion

            #endregion


        }
    }
}
