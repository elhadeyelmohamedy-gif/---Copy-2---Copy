# سكريبت إعداد قاعدة البيانات
Write-Host "بدء إعداد قاعدة البيانات..." -ForegroundColor Green

# تشغيل سكريبت إنشاء قاعدة البيانات
try {
    Write-Host "تشغيل سكريبت إنشاء قاعدة البيانات..." -ForegroundColor Yellow
    sqlcmd -S localhost -E -i "Database\BasetDB_Script.sql"
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "تم إنشاء قاعدة البيانات بنجاح" -ForegroundColor Green
        
        # تشغيل سكريبت البيانات التجريبية
      #  Write-Host "إضافة البيانات التجريبية..." -ForegroundColor Yellow
       # sqlcmd -S localhost -E -i "Database\SampleOrders.sql"
        
        if ($LASTEXITCODE -eq 0) {
            Write-Host "تم إضافة البيانات التجريبية بنجاح" -ForegroundColor Green
        } else {
            Write-Host "فشل في إضافة البيانات التجريبية" -ForegroundColor Red
        }
    } else {
        Write-Host "فشل في إنشاء قاعدة البيانات" -ForegroundColor Red
    }
} catch {
    Write-Host "خطأ: $_" -ForegroundColor Red
}

Write-Host "انتهى إعداد قاعدة البيانات" -ForegroundColor Green