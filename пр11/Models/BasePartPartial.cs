using System.Linq;

namespace PcBuilder
{
    public partial class basepart_
    {
        public string CategoryName
        {
            get
            {
                if (cpu_ != null) return "Процессор";
                if (motherboard_ != null) return "Материнская плата";
                if (ram_ != null) return "Оперативная память";
                if (gpu_ != null) return "Видеокарта";
                if (powersupply_ != null) return "Блок питания";
                if (case_ != null) return "Корпус";
                if (processorcooler_ != null) return "Кулер";
                if (storagedevice_ != null) return "Накопитель";
                return "Комплектующее";
            }
        }

        public string Characteristics
        {
            get
            {
                if (cpu_ != null)
                    return $"Сокет: {cpu_.socket_.name} | Ядер: {cpu_.numberofcores} | Частота: {cpu_.basecorefrequency}–{cpu_.maxcorefrequency} ГГц | TDP: {cpu_.thermalpower} Вт";
                if (motherboard_ != null)
                    return $"Сокет: {motherboard_.socket_.name} | Форм-фактор: {motherboard_.formfactor_.name} | Память: {motherboard_.memorytype_.name} ({motherboard_.memoryslots} слота)";
                if (ram_ != null)
                    return $"Тип: {ram_.memorytype_.name} | Объем: {ram_.capacity} ГБ ({ram_.count} шт.) | {ram_.ghz} МГц | Тайминги: {ram_.timings}";
                if (gpu_ != null)
                    return $"Видеопамять: {gpu_.videomemory} ГБ | Шина: {gpu_.memorybus} бит | БП от: {gpu_.recommendpower} Вт";
                if (powersupply_ != null)
                    return $"Мощность: {powersupply_.power} Вт | Сертификат: {powersupply_.certificate_.name} | Вентилятор: {powersupply_.fandimension_.name}";
                if (case_ != null)
                {
                    var formats = string.Join(", ", case_.boardformfactorcase_.Select(x => x.formfactor_.name));
                    return $"Размер: {case_.casesize_.name} | Платы: {formats} | Вентиляторов: {case_.fans}";
                }
                if (processorcooler_ != null)
                {
                    var sockets = string.Join(", ", processorcooler_.socketprocessorcooler_.Select(x => x.socket_.name));
                    return $"Сокеты: {sockets} | Трубок: {processorcooler_.heatpipes} | Шум: {processorcooler_.noiselevel} дБ";
                }
                if (storagedevice_ != null)
                {
                    string extra = storagedevice_.ssd_ != null ? $" | Ресурс: {storagedevice_.ssd_.tbw} TBW" :
                                   storagedevice_.hdd_ != null ? $" | Скорость: {storagedevice_.hdd_.rotationspeed} об/мин" : "";
                    return $"Тип: {storagedevice_.storagedevicetype_.name} | Объем: {storagedevice_.capacity} ГБ | {storagedevice_.storagedeviceinterface_.name}{extra}";
                }

                return "Характеристики не указаны";
            }
        }
    }
}
