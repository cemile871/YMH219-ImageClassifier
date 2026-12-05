Invoke-WebRequest -Uri "https://download.microsoft.com/download/3/E/1/3E1C3F21-ECDB-4869-8368-6DEBA77B919F/kagglecatsanddogs_5340.zip" -OutFile "$env:TEMP\catsdogs.zip"

Expand-Archive -Path "$env:TEMP\catsdogs.zip" -DestinationPath "$env:TEMP\MLDataset" -Force

New-Item -ItemType Directory -Force -Path "Dataset\Kedi"
New-Item -ItemType Directory -Force -Path "Dataset\Kopek"

Get-ChildItem "$env:TEMP\MLDataset\PetImages\Cat" -Filter "*.jpg" | Where-Object {$_.Length -gt 1024} | Get-Random -Count 100 | Copy-Item -Destination "Dataset\Kedi"

Get-ChildItem "$env:TEMP\MLDataset\PetImages\Dog" -Filter "*.jpg" | Where-Object {$_.Length -gt 1024} | Get-Random -Count 100 | Copy-Item -Destination "Dataset\Kopek"
