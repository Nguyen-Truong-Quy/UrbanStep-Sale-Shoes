import test from 'node:test';
import assert from 'node:assert/strict';

import {
  normalizeRevenueStatisticsResponse,
  pickPreferredRevenueDate,
  pickSelectedRevenuePoint,
} from './useRevenueStatistics.helpers.js';

test('normalizeRevenueStatisticsResponse maps orders for each series point', () => {
  const result = normalizeRevenueStatisticsResponse({
    summary: {
      totalRevenue: 520000,
      totalOrders: 1,
      averageOrderValue: 520000,
    },
    series: [
      {
        date: '2026-07-20T00:00:00',
        revenue: 520000,
        orderCount: 1,
        orders: [
          {
            orderId: 101,
            customerId: 12,
            customerName: 'Nguyen Van A',
            orderTime: '2026-07-20T10:15:00',
            grandTotal: 520000,
            orderStatus: 4,
            paymentStatus: 2,
          },
        ],
      },
    ],
    range: {
      from: '2026-07-20T00:00:00',
      to: '2026-07-20T00:00:00',
    },
  }, { from: '2026-07-20', to: '2026-07-20' });

  assert.equal(result.series[0].orders.length, 1);
  assert.equal(result.series[0].orders[0].orderId, 101);
  assert.equal(result.series[0].orders[0].customerName, 'Nguyen Van A');
  assert.equal(result.series[0].orders[0].paymentStatus, 2);
});

test('pickSelectedRevenuePoint returns matching date or first row fallback', () => {
  const series = [
    { date: '2026-07-20T00:00:00', orders: [{ orderId: 1 }] },
    { date: '2026-07-21T00:00:00', orders: [{ orderId: 2 }] },
  ];

  assert.equal(pickSelectedRevenuePoint(series, '2026-07-21').orders[0].orderId, 2);
  assert.equal(pickSelectedRevenuePoint(series, '2026-07-22').orders[0].orderId, 1);
});

test('pickPreferredRevenueDate returns first date with orders', () => {
  const series = [
    { date: '2026-07-19T00:00:00', orderCount: 0 },
    { date: '2026-07-20T00:00:00', orderCount: 0 },
    { date: '2026-07-21T00:00:00', orderCount: 1 },
  ];

  assert.equal(pickPreferredRevenueDate(series, '2026-07-19'), '2026-07-21');
});
