using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

var app = WebApplication.Create();

app.MapGet("/", () => @"
    <html>
      <head><title>Profile</title></head>
      <body>
        <h1>محمد عصام</h1>
        <p>DevOps Engineer بخبرة في Docker, Kubernetes, و Ansible</p>
        <p>
          <a href='https://github.com/mohamedessam1911' target='_blank'>GitHub</a> |
          <a href='https://linkedin.com/in/mohamedessam1911' target='_blank'>LinkedIn</a>
        </p>
      </body>
    </html>
");

app.Run("http://0.0.0.0:8000");
