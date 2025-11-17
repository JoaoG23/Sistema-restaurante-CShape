export const getStatusBadgeClass = (status: string): string => {
  switch (status) {
    case "Em preparo":
      return "badge bg-warning text-dark";
    case "Pronto":
      return "badge bg-success";
    case "Entregue":
      return "badge bg-secondary";
    default:
      return "badge bg-light text-dark";
  }
};
