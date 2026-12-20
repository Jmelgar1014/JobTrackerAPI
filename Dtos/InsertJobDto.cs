using System;
using System.ComponentModel.DataAnnotations;
using JobTrackerApi.Models;

namespace JobTrackerApi.Dtos;

public class InsertJobDto
{

  public required string JobTitle { get; set; }

  public required string Company { get; set; }

  public required string Salary { get; set; }

  public required string Status { get; set; }

  public string JobDescription {get; set;} = string.Empty;

  public required string Location {get;set; }

  public DateTime AppliedAt { get; set; }

  [Url]
  public string JobLink {get;set;} = string.Empty;
}
