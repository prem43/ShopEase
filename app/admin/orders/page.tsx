"use client"

import { useState } from "react"
import Link from "next/link"
import useSWR from "swr"
import { Button } from "@/components/ui/button"
import { Input } from "@/components/ui/input"
import { Card, CardContent, CardHeader } from "@/components/ui/card"
import { Badge } from "@/components/ui/badge"
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table"
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select"
import { DropdownMenu, DropdownMenuContent, DropdownMenuItem, DropdownMenuTrigger } from "@/components/ui/dropdown-menu"
import { Skeleton } from "@/components/ui/skeleton"
import { Search, MoreHorizontal, Eye, Truck, CheckCircle, XCircle } from "lucide-react"
import { useToast } from "@/hooks/use-toast"

const API_BASE_URL = process.env.NEXT_PUBLIC_API_URL || "https://localhost:7001/api"

interface Order {
  id: number
  orderNumber: string
  customerName: string
  customerEmail: string
  status: string
  total: number
  itemCount: number
  createdAt: string
}

async function fetchOrders(status?: string, search?: string) {
  const token = localStorage.getItem("token")
  const params = new URLSearchParams()
  if (status && status !== "all") params.append("status", status)
  if (search) params.append("search", search)

  const response = await fetch(`${API_BASE_URL}/admin/orders?${params}`, {
    headers: { Authorization: `Bearer ${token}` },
  })
  if (!response.ok) throw new Error("Failed to fetch")
  return response.json()
}

export default function AdminOrdersPage() {
  const [search, setSearch] = useState("")
  const [statusFilter, setStatusFilter] = useState("all")
  const { toast } = useToast()

  const { data, isLoading, mutate } = useSWR(["admin-orders", statusFilter, search], () =>
    fetchOrders(statusFilter, search),
  )

  // Mock data for display
  const orders: Order[] = data || [
    {
      id: 5,
      orderNumber: "ORD-2024-0005",
      customerName: "Emily Davis",
      customerEmail: "emily.davis@email.com",
      status: "Pending",
      total: 384.75,
      itemCount: 4,
      createdAt: "2024-01-19T10:30:00Z",
    },
    {
      id: 4,
      orderNumber: "ORD-2024-0004",
      customerName: "Sarah Williams",
      customerEmail: "sarah.williams@email.com",
      status: "Processing",
      total: 2157.84,
      itemCount: 2,
      createdAt: "2024-01-18T14:20:00Z",
    },
    {
      id: 3,
      orderNumber: "ORD-2024-0003",
      customerName: "Mike Johnson",
      customerEmail: "mike.johnson@email.com",
      status: "Shipped",
      total: 970.92,
      itemCount: 1,
      createdAt: "2024-01-15T09:15:00Z",
    },
    {
      id: 2,
      orderNumber: "ORD-2024-0002",
      customerName: "Jane Smith",
      customerEmail: "jane.smith@email.com",
      status: "Delivered",
      total: 483.84,
      itemCount: 2,
      createdAt: "2024-01-05T16:45:00Z",
    },
    {
      id: 1,
      orderNumber: "ORD-2024-0001",
      customerName: "John Doe",
      customerEmail: "john.doe@email.com",
      status: "Delivered",
      total: 1671.84,
      itemCount: 2,
      createdAt: "2023-12-20T11:00:00Z",
    },
  ]

  const updateOrderStatus = async (orderId: number, newStatus: string) => {
    try {
      const token = localStorage.getItem("token")
      await fetch(`${API_BASE_URL}/admin/orders/${orderId}/status`, {
        method: "PATCH",
        headers: {
          "Content-Type": "application/json",
          Authorization: `Bearer ${token}`,
        },
        body: JSON.stringify({ status: newStatus }),
      })
      toast({ title: "Success", description: `Order status updated to ${newStatus}` })
      mutate()
    } catch (error) {
      toast({ variant: "destructive", title: "Error", description: "Failed to update order status" })
    }
  }

  const getStatusBadge = (status: string) => {
    const colors: Record<string, string> = {
      Pending: "bg-warning/10 text-warning",
      Processing: "bg-primary/10 text-primary",
      Shipped: "bg-chart-2/10 text-chart-2",
      Delivered: "bg-success/10 text-success",
      Cancelled: "bg-destructive/10 text-destructive",
    }
    return <Badge className={colors[status] || "bg-muted"}>{status}</Badge>
  }

  return (
    <div className="p-8">
      <div className="mb-8">
        <h1 className="text-3xl font-bold">Orders</h1>
        <p className="text-muted-foreground">Manage and track customer orders</p>
      </div>

      <Card>
        <CardHeader>
          <div className="flex flex-col sm:flex-row gap-4">
            <div className="relative flex-1 max-w-sm">
              <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
              <Input
                placeholder="Search orders..."
                value={search}
                onChange={(e) => setSearch(e.target.value)}
                className="pl-10"
              />
            </div>
            <Select value={statusFilter} onValueChange={setStatusFilter}>
              <SelectTrigger className="w-40">
                <SelectValue placeholder="Filter by status" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">All Status</SelectItem>
                <SelectItem value="Pending">Pending</SelectItem>
                <SelectItem value="Processing">Processing</SelectItem>
                <SelectItem value="Shipped">Shipped</SelectItem>
                <SelectItem value="Delivered">Delivered</SelectItem>
                <SelectItem value="Cancelled">Cancelled</SelectItem>
              </SelectContent>
            </Select>
          </div>
        </CardHeader>
        <CardContent>
          {isLoading ? (
            <div className="space-y-4">
              {Array.from({ length: 5 }).map((_, i) => (
                <Skeleton key={i} className="h-16 w-full" />
              ))}
            </div>
          ) : (
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>Order</TableHead>
                  <TableHead>Customer</TableHead>
                  <TableHead>Date</TableHead>
                  <TableHead>Items</TableHead>
                  <TableHead>Total</TableHead>
                  <TableHead>Status</TableHead>
                  <TableHead className="w-12"></TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {orders.map((order) => (
                  <TableRow key={order.id}>
                    <TableCell className="font-medium">{order.orderNumber}</TableCell>
                    <TableCell>
                      <div>
                        <p>{order.customerName}</p>
                        <p className="text-sm text-muted-foreground">{order.customerEmail}</p>
                      </div>
                    </TableCell>
                    <TableCell>{new Date(order.createdAt).toLocaleDateString()}</TableCell>
                    <TableCell>{order.itemCount} items</TableCell>
                    <TableCell className="font-medium">${order.total.toFixed(2)}</TableCell>
                    <TableCell>{getStatusBadge(order.status)}</TableCell>
                    <TableCell>
                      <DropdownMenu>
                        <DropdownMenuTrigger asChild>
                          <Button variant="ghost" size="icon">
                            <MoreHorizontal className="h-4 w-4" />
                          </Button>
                        </DropdownMenuTrigger>
                        <DropdownMenuContent align="end">
                          <DropdownMenuItem asChild>
                            <Link href={`/admin/orders/${order.id}`}>
                              <Eye className="h-4 w-4 mr-2" />
                              View Details
                            </Link>
                          </DropdownMenuItem>
                          {order.status === "Pending" && (
                            <DropdownMenuItem onClick={() => updateOrderStatus(order.id, "Processing")}>
                              <CheckCircle className="h-4 w-4 mr-2" />
                              Mark Processing
                            </DropdownMenuItem>
                          )}
                          {order.status === "Processing" && (
                            <DropdownMenuItem onClick={() => updateOrderStatus(order.id, "Shipped")}>
                              <Truck className="h-4 w-4 mr-2" />
                              Mark Shipped
                            </DropdownMenuItem>
                          )}
                          {order.status === "Shipped" && (
                            <DropdownMenuItem onClick={() => updateOrderStatus(order.id, "Delivered")}>
                              <CheckCircle className="h-4 w-4 mr-2" />
                              Mark Delivered
                            </DropdownMenuItem>
                          )}
                          {order.status !== "Cancelled" && order.status !== "Delivered" && (
                            <DropdownMenuItem
                              onClick={() => updateOrderStatus(order.id, "Cancelled")}
                              className="text-destructive"
                            >
                              <XCircle className="h-4 w-4 mr-2" />
                              Cancel Order
                            </DropdownMenuItem>
                          )}
                        </DropdownMenuContent>
                      </DropdownMenu>
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          )}
        </CardContent>
      </Card>
    </div>
  )
}
