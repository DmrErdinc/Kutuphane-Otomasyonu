using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KutuphaneOtomasyon_DataAccess.Migrations
{
    public partial class mig_db4 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ÖDÜNÇ ALMA PROCEDURE
            migrationBuilder.Sql(@"
            CREATE OR ALTER PROCEDURE dbo.sp_borrow_copy
                @MemberId INT,
                @CopyId INT
            AS
            BEGIN
                SET NOCOUNT ON;

                BEGIN TRY
                    BEGIN TRANSACTION;

                    -- Kitap kopyası mevcut mu? (1 = Mevcut)
                    IF NOT EXISTS (
                        SELECT 1 FROM KitapKopyalari
                        WHERE KopyaId = @CopyId AND Durum = 1
                    )
                    BEGIN
                        RAISERROR('Kitap kopyası müsait değil.', 16, 1);
                        ROLLBACK TRANSACTION;
                        RETURN;
                    END

                    -- Ödünç kaydı oluştur
                    INSERT INTO Oduncler (UyeId, KopyaId, VerilmeTarihi, SonTeslimTarihi)
                    VALUES (@MemberId, @CopyId, GETDATE(), DATEADD(day, 14, GETDATE()));

                    -- Kopya durumunu güncelle (2 = OduncVerildi)
                    UPDATE KitapKopyalari
                    SET Durum = 2
                    WHERE KopyaId = @CopyId;

                    COMMIT TRANSACTION;
                END TRY
                BEGIN CATCH
                    IF @@TRANCOUNT > 0
                        ROLLBACK TRANSACTION;

                    THROW;
                END CATCH
            END
            ");

            // İADE PROCEDURE
            migrationBuilder.Sql(@"
            CREATE OR ALTER PROCEDURE dbo.sp_return_copy
                @LoanId INT
            AS
            BEGIN
                SET NOCOUNT ON;

                BEGIN TRY
                    BEGIN TRANSACTION;

                    DECLARE @CopyId INT;

                    SELECT @CopyId = KopyaId
                    FROM Oduncler
                    WHERE OduncId = @LoanId AND IadeTarihi IS NULL;

                    IF @CopyId IS NULL
                    BEGIN
                        RAISERROR('Geçerli bir ödünç kaydı bulunamadı.', 16, 1);
                        ROLLBACK TRANSACTION;
                        RETURN;
                    END

                    -- Ödünç kaydını kapat
                    UPDATE Oduncler
                    SET IadeTarihi = GETDATE()
                    WHERE OduncId = @LoanId;

                    -- Kitap kopyasını tekrar müsait yap (1 = Mevcut)
                    UPDATE KitapKopyalari
                    SET Durum = 1
                    WHERE KopyaId = @CopyId;

                    COMMIT TRANSACTION;
                END TRY
                BEGIN CATCH
                    IF @@TRANCOUNT > 0
                        ROLLBACK TRANSACTION;

                    THROW;
                END CATCH
            END
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP PROCEDURE IF EXISTS dbo.sp_borrow_copy;");
            migrationBuilder.Sql(@"DROP PROCEDURE IF EXISTS dbo.sp_return_copy;");
        }
    }
}
