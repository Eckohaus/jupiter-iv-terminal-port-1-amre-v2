using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AMRE.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EngineController : ControllerBase
{
    // This endpoint will live at: http://.../api/engine/pulse
    [HttpGet("pulse")]
    public IActionResult GetMotorPulse()
    {
        try
        {
            // 1. Configure the OS Bridge
            var processInfo = new ProcessStartInfo
            {
                // For this test, we are asking the OS for its Python version.
                // Later, this will be "gfortran" or the direct path to "base_equation.bin"
                FileName = "python3", 
                Arguments = "--version",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            // 2. Fire the Process
            using var process = Process.Start(processInfo);
            if (process == null) return StatusCode(500, "Failed to ignite process.");
            
            // 3. Capture the Output from the OS
            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();
            process.WaitForExit();

            // 4. Return the data to the Blazor Frontend
            if (!string.IsNullOrEmpty(error))
            {
                return Ok(new { status = "Engine Reached, but threw an error", os_response = error.Trim() });
            }

            return Ok(new { status = "Synapse Online", os_response = output.Trim() });
        }
        catch (Exception ex)
        {
            // Catch OS-level mapping errors (e.g., if 'python3' isn't in the system PATH)
            return StatusCode(500, new { error = "Fatal Bridge Error: " + ex.Message });
        }
    }
}