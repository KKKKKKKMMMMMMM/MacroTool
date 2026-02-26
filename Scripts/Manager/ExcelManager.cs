using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NPOI;
using NPOI.SS.UserModel;
using NPOI.XSSF;
using NPOI.XSSF.UserModel;
using System.IO;
using System.Windows;

namespace WPFHan
{
    public class ExcelManager
    {
        public static ExcelManager Instance { get; private set; } = new ExcelManager();

        public ExcelData LoadExcelData(string path)
        {
            using var file = new FileStream(path, FileMode.Open, FileAccess.Read);
            IWorkbook workbook = WorkbookFactory.Create(file);
            ISheet sheet = workbook.GetSheetAt(0);
            for (int r = sheet.FirstRowNum; r <= sheet.LastRowNum; r++)
            {
                IRow row = sheet.GetRow(r);
                if (row == null || row.FirstCellNum < 0)
                {
                    continue;
                }

                string firstValue = row.GetCell(row.FirstCellNum)?.ToString();
                if (string.IsNullOrWhiteSpace(firstValue))
                {
                    continue;
                }

                return CheckHeader(sheet, row, r); // 여기서 헤더로 판단
            }
            return null;
        }

        private ExcelData CheckHeader(ISheet sheet, IRow row, int r)
        {
            Dictionary<string, int> header = new Dictionary<string, int>();
            for (int index = row.FirstCellNum; index < row.LastCellNum; index++)
            {
                ICell cell = row.GetCell(index);
                string item = cell?.ToString()?.Trim();
                if (string.IsNullOrEmpty(item) == false)
                {// 헤더에 항목(이름, 주소, ... 등), 몇행(c)인지 추가
                    header.TryAdd(item, index); // 중복 방지
                }
            }
            List<RowData> datas = LoadData(r + 1, sheet, header);
            return datas.Count > 0 ? new ExcelData { header = header, datas = datas } : null;
        }

        public List<RowData> LoadData(int start, ISheet sheet, Dictionary<string, int> header)
        {
            List<RowData> ret = new List<RowData>();
            int count = 1;
            for (int i = start; i <= sheet.LastRowNum; ++i)
            {
                IRow row = sheet.GetRow(i);
                if (row == null)
                {
                    continue;
                }

                RowData data = new RowData { num = count++ };
                foreach (var (key, index) in header)
                {
                    ICell cell = row.GetCell(index);
                    string cellvalue = cell?.ToString();
                    if (string.IsNullOrEmpty(cellvalue) == false)
                    {
                        data.Cells[key] = cellvalue;
                    }
                }

                if (header.Count != data.Cells.Count)
                {// 헤더와 수가 다름 : 비어있는 셀이 있음
                    break;
                }
                ret.Add(data);
            }
            return ret;
        }

    }
}
