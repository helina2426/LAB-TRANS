using System.Security.Cryptography.X509Certificates;
using Microsoft.Net.Http.Headers;

public class Enrollment
{
 public string StudentId {get;set; } = string.Empty;
 public string CourseCode {get;set; } = string.Empty;
 public DateTime ProcesseAt {get;set; }
}