using System;
using System.Drawing;

namespace BSU.Utils.ScreenHandler
{
    public class CaptureScreen
    {

        protected static IntPtr m_HBitmap;



        public static Bitmap GetDesktopImage()
        {
            //В размер переменной мы должны сохранить размер экрана.
            SIZE size;

            //В размер переменной мы должны сохранить размер экрана.
            IntPtr hBitmap;

            //Здесь мы получаем дескриптор контекста устройства рабочего стола.
            IntPtr hDC = PlatformInvokeUSER32.GetDC
                          (PlatformInvokeUSER32.GetDesktopWindow());

            //Здесь мы делаем контекст устройства

            IntPtr hMemDC = PlatformInvokeGDI32.CreateCompatibleDC(hDC);

            //Мы передаем SM_CXSCREEN константа GetSystemMetrics               // и получить X координаты экрана.
            size.cx = PlatformInvokeUSER32.GetSystemMetrics
                      (PlatformInvokeUSER32.SM_CXSCREEN);

            //Мы передаем SM_CYSCREEN константа GetSystemMetrics и получить Y координаты экрана.
            size.cy = PlatformInvokeUSER32.GetSystemMetrics
                      (PlatformInvokeUSER32.SM_CYSCREEN);

            //Мы создаем совместимое растровое изображение экрана с размером с помощью
            //контекст устройства экрана.
            hBitmap = PlatformInvokeGDI32.CreateCompatibleBitmap
                        (hDC, size.cx, size.cy);

            //Как hBitmap IntPtr, мы не можем проверить его значение null.
            //Для этой цели используется значение IntPtr.Zero.
            if (hBitmap != IntPtr.Zero)
            {
                //Здесь мы выбираем совместимое растровое изображение в памяти устройства
                //контекст и держит ссылку на старый битовый массив.
                IntPtr hOld = (IntPtr)PlatformInvokeGDI32.SelectObject
                                       (hMemDC, hBitmap);
                //Мы копируем Битовый массив к контексту устройства памяти.
                PlatformInvokeGDI32.BitBlt(hMemDC, 0, 0, size.cx, size.cy, hDC,
                                           0, 0, PlatformInvokeGDI32.SRCCOPY);
                //Мы выбираем старый битовый массив назад к контексту устройства памяти.
                PlatformInvokeGDI32.SelectObject(hMemDC, hOld);
                //Мы удаляем контекст устройства памяти.
                PlatformInvokeGDI32.DeleteDC(hMemDC);
                //Мы выпускаем контекст устройства экрана.
                PlatformInvokeUSER32.ReleaseDC(PlatformInvokeUSER32.
                                               GetDesktopWindow(), hDC);
                //Изображение создано и сохранено в локальную переменную

                Bitmap bmp = System.Drawing.Image.FromHbitmap(hBitmap);
                //Освободим память, чтобы избежать утечек памяти.
                PlatformInvokeGDI32.DeleteObject(hBitmap);
                // сборщик мусора.
                GC.Collect();
                //Вернем изображение
                return bmp;
            }
            //Если hBitmap пустой, возвратите пустой указатель.
            return null;
        }

    }
}
