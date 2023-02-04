import { Constants } from './../util/constants';
import { DatePipe } from '@angular/common';
import * as moment from 'moment';
import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'DateFormatPipe',
})
export class DateTimeFormatPipe extends DatePipe implements PipeTransform {
  transform(value: any, args?: any): any {
    const dateMoment: moment.Moment = moment(value, 'DD/MM/YYYY hh:mm:ss');
    const dateJS: Date = dateMoment.toDate();
    return super.transform(dateJS, Constants.DATE_TIME_FMT);
  }
}
