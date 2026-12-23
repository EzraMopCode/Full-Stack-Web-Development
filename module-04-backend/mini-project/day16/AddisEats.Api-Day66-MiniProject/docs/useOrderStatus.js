// Module 3 frontend client for the order hub.
// accessTokenFactory is a function: called on every connect
// and reconnect, so a refreshed token is picked up.
import * as signalR from "@microsoft/signalr";

export function watchOrder(orderId, getAccessToken, onStatus,
                           refetchOrder) {
  const connection = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5217/hubs/orders", {
      accessTokenFactory: () => getAccessToken(),
    })
    .withAutomaticReconnect([0, 2000, 5000, 10000])
    .build();

  connection.on("OrderStatusChanged", (p) => onStatus(p.status));

  // A reconnection is a new connection id with no groups:
  // re-join, then refetch current state over HTTP.
  connection.onreconnected(async () => {
    await connection.invoke("Watch", orderId);
    await refetchOrder(orderId);
  });

  return (async () => {
    await connection.start();
    await connection.invoke("Watch", orderId);
    return connection; // caller stops it on unmount
  })();
}
