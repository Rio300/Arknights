@echo off
chcp 65001 > nul
echo.
echo  [Table Converter]  xlsx -^> csv
echo  ─────────────────────────────────────
echo.

powershell -NoProfile -ExecutionPolicy Bypass -Command "& {
    $tableDir = Split-Path -Parent '%~f0'
    $unityData = [System.IO.Path]::GetFullPath((Join-Path $tableDir '..\Assets\Data\Prototype\SpriteCombat'))

    if (-not (Test-Path $unityData)) {
        Write-Host '  [오류] Unity 데이터 폴더를 찾을 수 없습니다:' -ForegroundColor Red
        Write-Host "  $unityData"
        exit 1
    }

    $xlFiles = Get-ChildItem $tableDir -Filter '*.xlsx'
    if ($xlFiles.Count -eq 0) {
        Write-Host '  [경고] xlsx 파일이 없습니다.' -ForegroundColor Yellow
        exit 0
    }

    $xl = New-Object -ComObject Excel.Application
    $xl.Visible = $false
    $xl.DisplayAlerts = $false

    foreach ($f in $xlFiles) {
        Write-Host ('  변환: ' + $f.Name) -ForegroundColor Cyan
        $wb = $xl.Workbooks.Open($f.FullName)

        $tmp = Join-Path ([System.IO.Path]::GetTempPath()) ($f.BaseName + '_conv.csv')
        $wb.SaveAs($tmp, 6)   # 6 = xlCSV
        $wb.Close($false)

        $dest = Join-Path $unityData ($f.BaseName + '.csv')
        Copy-Item $tmp $dest -Force
        Remove-Item $tmp -Force

        Write-Host ('    -> ' + $dest) -ForegroundColor Green
    }

    $xl.Quit()
    [Runtime.InteropServices.Marshal]::ReleaseComObject($xl) | Out-Null

    Write-Host ''
    Write-Host '  완료! Unity에서 Ctrl+R (Assets > Refresh) 하세요.' -ForegroundColor White
}"

echo.
pause
