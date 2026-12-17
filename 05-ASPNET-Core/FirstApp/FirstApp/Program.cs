namespace FirstApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //detect that we will execute in MVC design pattern
            //adding services to the project by 'Services'
            builder.Services.AddControllersWithViews();
            var app = builder.Build();

            //must have environment for live (production) , environment for testing
            //Configure the HTTP pipline
            if (!app.Environment.IsDevelopment())
            {
                //if is not development--> directi the error to custom view
                app.UseExceptionHandler("/Home/Error");

                //server that i can controll on it
                //to convert a HTTP request to HTTPs request automatic
                app.UseHsts();
            }

            //is i have SSL ceritificate -->automatic direct to HTTPs server
            app.UseHttpsRedirection();

            //static file png,pdf,js..... ---> its location in www.root unique folder
            app.UseStaticFiles();

            //routing--> how can i manage the URl
            app.UseRouting();

            //manage the view of URL
            //must create controller folder to make this route run successfully
            //app.MapControllerRoute
            //    (
            //    name: "default",
            //    pattern: "{controller=Home}/{action=Index}/{id?}"

            //    );

            //enable multi controllers
            //any routing shape doesnot match with these (MapControllerRoutes)
            //---> app does not regonize it
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute
                (
                name: "default",
                pattern: "{controller=Employees}/{action=List}/{id?}"

                );

                endpoints.MapControllerRoute(
                     name: "default",
                  pattern: "{controller=Employees}/{action=Index}/{id?}");
            }
            );


            //for login,...
            app.UseAuthorization();

            // '/' its present the project route
             //app.MapGet("/", () => "Hello World!");

            app.Run();
        }
    }
}
