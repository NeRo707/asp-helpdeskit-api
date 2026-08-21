namespace HelpdeskIT.Api.Models;

public enum Role {
  ADMIN,
  TECHNICIAN,
  USER
}

public enum AssetStatus {
  ACTIVE,
  INACTIVE,
  UNDER_MAINTENANCE,
  DECOMMISSIONED
}

public enum TicketStatus {
  OPEN,
  IN_PROGRESS,
  ON_HOLD,
  RESOLVED,
  CLOSED
}

public enum TicketPriority {
  LOW,
  MEDIUM,
  HIGH,
  CRITICAL
}

public enum EntityType {
  COMPUTER,
  PERIPHERAL,
  NETWORK_DEVICE
}

public enum PeripheralType {
  MONITOR,
  KEYBOARD,
  MOUSE,
  PRINTER,
  SCANNER,
  WEBCAM,
  HEADSET,
  USB_HUB,
  DOCKING_STATION,
  OTHER
}

public enum NetworkDeviceType {
  SWITCH,
  ROUTER,
  FIREWALL,
  ACCESS_POINT,
  MODEM,
  OTHER
}
