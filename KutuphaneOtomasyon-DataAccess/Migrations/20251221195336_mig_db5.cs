using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KutuphaneOtomasyon_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class mig_db5 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
            CREATE OR ALTER PROCEDURE dbo.sp_borrow_copy
                @MemberId INT,
                @CopyId INT
            AS
            BEGIN
                SET NOCOUNT ON;

                BEGIN TRY
                    BEGIN TRAN;

                    -- 1) Kopya mevcut mu?
                    IF NOT EXISTS (
                        SELECT 1
                        FROM dbo.KitapKopyalari
                        WHERE KopyaId = @CopyId
                          AND Durum = 1 -- Mevcut
                    )
                    BEGIN
                        THROW 50001, 'Bu kitap kopyası şu anda müsait değil.', 1;
                    END

                    -- 2) Üyenin aktif ödünç kontrolü (istersen kaldır)
                    IF EXISTS (
                        SELECT 1
                        FROM dbo.Oduncler
                        WHERE UyeId = @MemberId
                          AND IadeTarihi IS NULL
                    )
                    BEGIN
                        THROW 50002, 'Üyenin zaten aktif bir ödünç kaydı var.', 1;
                    END

                    -- 3) Ödünç kaydı oluştur
                    INSERT INTO dbo.Oduncler (UyeId, KopyaId, VerilmeTarihi, SonTeslimTarihi)
                    VALUES (@MemberId, @CopyId, GETDATE(), DATEADD(day, 14, GETDATE()));

                    -- 4) Kopya durumunu güncelle
                    UPDATE dbo.KitapKopyalari
                    SET Durum = 2 -- OduncVerildi
                    WHERE KopyaId = @CopyId;

                    COMMIT;
                END TRY
                BEGIN CATCH
                    IF @@TRANCOUNT > 0 ROLLBACK;

                    DECLARE @Msg NVARCHAR(2048) = ERROR_MESSAGE();
                    DECLARE @State INT = ERROR_STATE();
                    THROW 51000, @Msg, @State;
                END CATCH
            END
            ");

            migrationBuilder.Sql(@"
            CREATE OR ALTER PROCEDURE dbo.sp_return_copy
                @LoanId INT
            AS
            BEGIN
                SET NOCOUNT ON;

                BEGIN TRY
                    BEGIN TRAN;

                    DECLARE @CopyId INT;

                    SELECT @CopyId = KopyaId
                    FROM dbo.Oduncler
                    WHERE OduncId = @LoanId
                      AND IadeTarihi IS NULL;

                    IF @CopyId IS NULL
                    BEGIN
                        THROW 50003, 'Geçersiz veya zaten iade edilmiş ödünç kaydı.', 1;
                    END

                    -- 1) İade tarihi güncelle
                    UPDATE dbo.Oduncler
                    SET IadeTarihi = GETDATE()
                    WHERE OduncId = @LoanId;

                    -- 2) Kopya durumunu tekrar mevcut yap
                    UPDATE dbo.KitapKopyalari
                    SET Durum = 1 -- Mevcut
                    WHERE KopyaId = @CopyId;

                    COMMIT;
                END TRY
                BEGIN CATCH
                    IF @@TRANCOUNT > 0 ROLLBACK;

                    DECLARE @Msg NVARCHAR(2048) = ERROR_MESSAGE();
                    DECLARE @State INT = ERROR_STATE();
                    THROW 51000, @Msg, @State;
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
