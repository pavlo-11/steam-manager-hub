param(
    [Parameter(Mandatory)][string]$Scenario,
    [ValidateRange(1, 86400)][int]$Seconds = 60,
    [ValidateRange(1, 300)][int]$IntervalSeconds = 5,
    [string]$CsvPath = ".\sam-performance.csv"
)

# Observes existing processes only. Select the scenario in SAM before sampling.
$timer = [Diagnostics.Stopwatch]::StartNew()
do {
    $elapsed = [Math]::Round($timer.Elapsed.TotalSeconds, 3)
    foreach ($process in @(Get-Process -Name SAM,SAM.GameTime.Worker -ErrorAction SilentlyContinue)) {
        try {
            [pscustomobject]@{
                Scenario       = $Scenario
                ElapsedSeconds = $elapsed
                Process        = $process.ProcessName
                PID            = $process.Id
                WorkingSetMiB  = [Math]::Round($process.WorkingSet64 / 1MB, 2)
                PrivateMiB     = [Math]::Round($process.PrivateMemorySize64 / 1MB, 2)
                CpuSeconds     = [Math]::Round($process.TotalProcessorTime.TotalSeconds, 3)
                Threads        = $process.Threads.Count
                Handles        = $process.HandleCount
            } | Export-Csv -LiteralPath $CsvPath -Append -NoTypeInformation -Encoding UTF8
        } catch [InvalidOperationException] {
            # A worker can exit between enumeration and sampling.
        } finally {
            $process.Dispose()
        }
    }
    if ($timer.Elapsed.TotalSeconds -ge $Seconds) { break }
    Start-Sleep -Seconds ([Math]::Min($IntervalSeconds, [Math]::Max(1, [Math]::Ceiling($Seconds - $timer.Elapsed.TotalSeconds))))
} while ($true)
