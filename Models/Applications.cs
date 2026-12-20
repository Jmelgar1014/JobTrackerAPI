using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobTrackerApi.Models;

public class Applications
{
  [Key]
  [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
  public int Id { get; set; }

  public required string JobTitle { get; set; }

  public required string Company { get; set; }

  public required string Salary { get; set; }

  public required string UserId { get; set; }

  public required string Status { get; set; }

  public string JobDescription {get; set;} = string.Empty;

  public required string Location {get; set;} 

  public DateTime AppliedAt { get; set; }

  [Url]
  public string JobLnk {get; set;} = string.Empty;
}
