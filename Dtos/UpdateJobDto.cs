using System.ComponentModel.DataAnnotations;

namespace JobTrackerApi.Dtos;

public class UpdateJobDto

{
  public string? JobTitle { get; set; }
  public string? Company { get; set; }
  public string? Salary { get; set; }
  public string? Status { get; set; }
  public string? JobDescription { get; set; }

  public DateTime? AppliedAt {get; set;}

  public string? Location {get;set;}

  [Url]
  public string? JobLink {get;set;}
}


