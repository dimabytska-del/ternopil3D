using System;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Diagnostics;
using System.Threading.Tasks;
[assembly: AssemblyTitle("Ternopil 3D • Встановлення")]
[assembly: AssemblyVersion("1.0.0.0")]
class Setup:Form {
 const string hash="C958E82B41A139D2608CD85BCE93D3F084EE1B4C7D218791215C71EA4C9A4DBC";
 const string url="https://github.com/dimabytska-del/ternopil3D/releases/download/v1.0.0/Ternopil.gz";
 static Stream Res(string n){return Assembly.GetExecutingAssembly().GetManifestResourceStream(n);}
 static string credits=new StreamReader(Res("CREDITS.txt")).ReadToEnd().Replace("\r","").Replace("\n",Environment.NewLine);
 static Color navy=Color.FromArgb(13,39,66),blue=Color.FromArgb(0,98,172),paper=Color.FromArgb(245,248,251);
 Panel area=new Panel(); Button next,back;Label title,step,status;ProgressBar bar;
 CheckBox desktop,start,pin,task,launch;TextBox folder;bool busy;int page;
 string exe;
 T Put<T>(T c,Control parent,int x,int y,int w,int h,string text,int size,bool bold=false)where T:Control{
 c.SetBounds(x,y,w,h);c.Text=text;c.Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);c.ForeColor=navy;parent.Controls.Add(c);return c;}
 Button Btn(Control p,int x,int y,int w,string text,bool primary){
 var c=Put(new Button(),p,x,y,w,44,text,15,true);c.FlatStyle=FlatStyle.Flat;c.FlatAppearance.BorderSize=0;c.BackColor=primary?blue:Color.FromArgb(225,234,242);c.ForeColor=primary?Color.White:navy;c.Cursor=Cursors.Hand;return c;}
 CheckBox Check(string text,int y,bool yes){var c=Put(new CheckBox(),area,0,y,461,34,text,16);c.Checked=yes;return c;}
 Label Info(string s,int y,int h){return Put(new Label(),area,0,y,466,h,s,16);}
 Setup(){
 Text="Ternopil 3D   •   Встановлення";Icon=new Icon(Res("crest.ico"));ClientSize=new Size(840,548);BackColor=paper;StartPosition=FormStartPosition.CenterScreen;FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;AutoScaleMode=AutoScaleMode.None;
 var left=Put(new Panel(),this,0,0,296,548,"",14);left.BackColor=navy;
 var pic=Put(new PictureBox(),left,0,240,296,308,"",14);pic.Image=Image.FromStream(Res("spot45.jpg"));pic.SizeMode=PictureBoxSizeMode.CenterImage;
 var crest=Put(new PictureBox(),left,28,24,64,78,"",14);crest.Image=Image.FromStream(Res("crest.png"));crest.SizeMode=PictureBoxSizeMode.Zoom;
 Put(new Label(),left,26,113,264,52,"Ternopil 3D",39,true).ForeColor=Color.White;
 Put(new Label(),left,30,173,260,35,"Тернопіль  •  Україна",17).ForeColor=Color.LightBlue;
 Put(new Panel(),left,0,235,296,5,"",10).BackColor=Color.Gold;
 step=Put(new Label(),this,334,32,475,26,"",14,true);step.ForeColor=blue;
 title=Put(new Label(),this,331,65,491,52,"",28,true);
 area.SetBounds(335,124,470,332);Controls.Add(area);
 next=Btn(this,603,475,200,"Далі",true);back=Btn(this,334,475,123,"Назад",false);
 next.Click+=async (s,e)=>{if(page==2)await Install();else if(page==4)Finish();else ShowPage(page+1);};
 back.Click+=(s,e)=>{if(page==0)Close();else ShowPage(page-1);};
 FormClosing+=(s,e)=>{if(busy)e.Cancel=true;};AcceptButton=next;ShowPage(0);}
 void ShowPage(int n){
 page=n;area.Controls.Clear();step.Text="КРОК  "+(n+1)+"  /  5      •      WINDOWS x64     /     1.0.0";
 title.Text=new[]{"Вітаємо в Тернополі","Автори й джерела","Де встановити програму?","Встановлення","Усе готово!"}[n];
 next.Text=n==2?"Встановити":n==4?"Завершити":"Далі   →";back.Text=n==0?"Скасувати":"Назад";back.Visible=n<3;next.Enabled=n!=3;
 if(n==0){Info("Прогуляйтеся Театральним майданом, пролетіть над ставом і знайдіть свою вулицю у тривимірній моделі міста.",5,92);
 Info("Майстер допоможе вибрати папку та ярлики. Після встановлення місто працює без інтернету.",125,75);
 var a=Info("Завантаження з GitHub     134 МБ\nНа диску після встановлення     522 МБ",235,80);a.ForeColor=blue;}
 if(n==1){var c=Put(new RichTextBox(),area,0,0,463,324,"",15);c.ReadOnly=true;c.BackColor=Color.White;c.BorderStyle=BorderStyle.None;c.Text=credits;c.LinkClicked+=(s,e)=>{if(e.LinkText.StartsWith("https://"))Process.Start(e.LinkText);};}
 if(n==2){Info("Папка програми для вашого облікового запису",0,30);
 if(folder==null){folder=Put(new TextBox(),area,0,39,350,31,Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs","Ternopil 3D"),15);
 desktop=Check("Створити ярлик на робочому столі",90,true);start=Check("Додати до списку програм у «Пуск»",127,true);pin=Check("Закріпити в меню «Пуск»",164,false);task=Check("Закріпити на панелі завдань",201,false);}
 else area.Controls.AddRange(new Control[]{folder,desktop,start,pin,task});
 Btn(area,360,30,103,"Змінити",false).Click+=(s,e)=>{using(var d=new FolderBrowserDialog()){d.Description="Виберіть батьківську папку";if(d.ShowDialog()==DialogResult.OK)folder.Text=Path.Combine(d.SelectedPath,"Ternopil 3D");}};
 Info("Для закріплення майстер відкриє Провідник. Потрібні команди оберіть правою кнопкою миші у Windows.",251,79);}
 if(n==3){status=Info("Підготовка…",25,65);bar=Put(new ProgressBar(),area,0,103,460,14,"",12);Info("Після завантаження перевіримо SHA-256 програми та створимо вибрані ярлики.",156,88);}
 if(n==4){Info("Ternopil 3D встановлено у папці\n"+Path.GetDirectoryName(exe),0,82);launch=Check("Запустити Ternopil 3D після завершення",92,true);
 if(pin.Checked||task.Checked)Info("У Провіднику натисніть правою кнопкою на Ternopil.exe і виберіть закріплення "+(pin.Checked?"у «Пуск» ":"")+(task.Checked?"на панелі завдань ":"")+". За потреби відкрийте «Показати додаткові параметри».",148,146);
 else Info("W A S D   •   рух        G   •   ходьба або політ\nПрава кнопка миші   •   огляд",174,84);}}
 static void Link(string dir,string file){
 dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
 dynamic link=shell.CreateShortcut(Path.Combine(dir,"Ternopil 3D.lnk"));link.TargetPath=file;link.WorkingDirectory=Path.GetDirectoryName(file);link.IconLocation=file+",0";link.Save();}
 static void Extract(Stream src,string dir,Action<int> update){
 Directory.CreateDirectory(dir);string tmp=Path.Combine(dir,Guid.NewGuid()+".tmp"),dest=Path.Combine(dir,"Ternopil.exe");
 try{using(var gz=new GZipStream(src,CompressionMode.Decompress))using(var output=File.Create(tmp)){
 byte[] buf=new byte[262144];int n,last=-1;while((n=gz.Read(buf,0,buf.Length))>0){output.Write(buf,0,n);if(output.Length>521761792)throw new InvalidDataException();int t=(int)(output.Length*100/521761792);if(t!=last)update(last=t);}}
 using(var sha=SHA256.Create())using(var f=File.OpenRead(tmp))if(BitConverter.ToString(sha.ComputeHash(f)).Replace("-","")!=hash)throw new InvalidDataException("Перевірка SHA-256 не пройдена.");
 if(File.Exists(dest)){using(var sha=SHA256.Create())using(var f=File.OpenRead(dest))if(BitConverter.ToString(sha.ComputeHash(f)).Replace("-","")!=hash)throw new IOException("У цій папці вже є інша версія. Виберіть нову папку.");}
 else File.Move(tmp,dest);File.WriteAllText(Path.Combine(dir,"Ternopil3D-Credits.txt"),credits,System.Text.Encoding.UTF8);}
 finally{if(File.Exists(tmp))File.Delete(tmp);}}
 async Task Install(){
 string tmp=Path.GetTempFileName();busy=true;
 try{string dir=Path.GetFullPath(folder.Text);exe=Path.Combine(dir,"Ternopil.exe");ShowPage(3);
 string payload=Path.Combine(Application.StartupPath,"Ternopil.gz");
 if(!File.Exists(payload)){payload=tmp;ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
 using(var client=new WebClient()){client.Headers["User-Agent"]="Ternopil3D-Setup/1.0";client.DownloadProgressChanged+=(s,e)=>{bar.Value=Math.Max(0,e.ProgressPercentage*7/10);status.Text="Завантаження   •   "+e.BytesReceived/1000000+" / 134 МБ";};await client.DownloadFileTaskAsync(new Uri(url),tmp);}}
 status.Text="Розпакування та перевірка файлів…";bar.Value=70;
 await Task.Run(()=>{using(var f=File.OpenRead(payload))Extract(f,dir,v=>BeginInvoke((Action)(()=>bar.Value=70+v*29/100)));});
 if(desktop.Checked)Link(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),exe);
 if(start.Checked)Link(Environment.GetFolderPath(Environment.SpecialFolder.Programs),exe);
 ShowPage(4);}
 catch(Exception ex){MessageBox.Show(ex.Message,"Не вдалося завершити встановлення");ShowPage(2);}
 finally{busy=false;File.Delete(tmp);}}
 void Finish(){try{if(launch.Checked)Process.Start(new ProcessStartInfo(exe){WorkingDirectory=Path.GetDirectoryName(exe)});if(pin.Checked||task.Checked)Process.Start("explorer.exe","/select,\""+exe+"\"");Close();}catch(Exception e){MessageBox.Show(e.Message);}}
 [STAThread]static int Main(string[] args){
 Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
 #if TEST
 if(args.Length==1&&args[0]=="--check"){try{using(var s=new Setup()){
 s.StartPosition=FormStartPosition.Manual;s.Location=new Point(-5000,-5000);s.Show();for(int i=0;i<=4;i++){s.exe=Path.Combine(Environment.CurrentDirectory,"Ternopil.exe");s.ShowPage(i);Application.DoEvents();using(var b=new Bitmap(s.Width,s.Height)){s.DrawToBitmap(b,s.ClientRectangle);b.Save("page"+i+".png");}}
 string dest=Path.Combine(Environment.CurrentDirectory,"trial");using(var f=File.OpenRead("Ternopil.gz"))Extract(f,dest,v=>{});Link(dest,Path.Combine(dest,"Ternopil.exe"));}return 0;}catch(Exception e){File.WriteAllText("check.log",e.ToString());return 1;}}
 #endif
 Application.Run(new Setup());return 0;}}


