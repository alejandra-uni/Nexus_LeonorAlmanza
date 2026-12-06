using System.Drawing.Drawing2D;
namespace NexusGame.UI;
public class StoryScene:Form {
 readonly System.Windows.Forms.Timer clock=new(){Interval=30}; int frame; readonly string heading,script; readonly bool ending;
 public StoryScene(string title,string text,bool final){heading=title;script=text;ending=final;ClientSize=new Size(850,520);StartPosition=FormStartPosition.CenterParent;FormBorderStyle=FormBorderStyle.None;DoubleBuffered=true;KeyPreview=true;Shown+=(_,_)=>clock.Start();clock.Tick+=(_,_)=>{frame++;Invalidate();};KeyDown+=(_,e)=>{if(e.KeyCode==Keys.Enter){if(frame<(ending?35:0)+script.Length)frame=(ending?35:0)+script.Length;else Close();}};FormClosed+=(_,_)=>clock.Dispose();}
 protected override void OnPaint(PaintEventArgs e){var g=e.Graphics;Art.Sky(g,850,520,frame);if(ending&&frame<35){using var b=new SolidBrush(Color.FromArgb(255-frame*7,Color.White));g.FillRectangle(b,ClientRectangle);return;}using var title=new Font("Segoe UI",24,FontStyle.Bold);using var body=new Font("Segoe UI",15);g.DrawString(heading,title,Brushes.Plum,40,35);g.DrawString(script.Substring(0,Math.Clamp(frame-(ending?35:0),0,script.Length)),body,Brushes.Lavender,new RectangleF(45,110,760,350));g.DrawRectangle(Pens.MediumPurple,25,20,800,480);g.DrawString(frame<(ending?35:0)+script.Length?"ENTER · mostrar texto":"ENTER · continuar",body,Brushes.LightCyan,45,475);}
}
