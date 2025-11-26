"use client"

import useSWR from "swr"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { DollarSign, ShoppingCart, Package, Users, TrendingUp, TrendingDown, ArrowRight, Tag } from "lucide-react"
import Link from "next/link"
import { Button } from "@/components/ui/button"

const API_BASE_URL = process.env.NEXT_PUBLIC_API_URL || "https://localhost:7001/api"

async function fetchDashboardStats() {
  const token = localStorage.getItem("token")
  const response = await fetch(`${API_BASE_URL}/admin/dashboard`, {
    headers: { Authorization: `Bearer ${token}` },
  })
  if (!response.ok) throw new Error("Failed to fetch")
  return response.json()
}

export default function AdminDashboard() {
  const { data, isLoading } = useSWR("admin-dashboard", fetchDashboardStats)

  const stats = data || {
    totalRevenue: 45678.9,
    totalOrders: 156,
    totalProducts: 36,
    totalCustomers: 89,
    revenueGrowth: 12.5,
    orderGrowth: 8.3,
    recentOrders: [],
  }

  const statCards = [
    {
      title: "Total Revenue",
      value: `$${stats.totalRevenue?.toLocaleString() || "0"}`,
      change: stats.revenueGrowth || 0,
      icon: DollarSign,
      color: "text-success",
      bgColor: "bg-success/10",
    },
    {
      title: "Total Orders",
      value: stats.totalOrders?.toString() || "0",
      change: stats.orderGrowth || 0,
      icon: ShoppingCart,
      color: "text-primary",
      bgColor: "bg-primary/10",
    },
    {
      title: "Total Products",
      value: stats.totalProducts?.toString() || "0",
      change: 0,
      icon: Package,
      color: "text-warning",
      bgColor: "bg-warning/10",
    },
    {
      title: "Total Customers",
      value: stats.totalCustomers?.toString() || "0",
      change: 5.2,
      icon: Users,
      color: "text-chart-2",
      bgColor: "bg-chart-2/10",
    },
  ]

  return (
    <div className="p-8">
      <div className="mb-8">
        <h1 className="text-3xl font-bold">Dashboard</h1>
        <p className="text-muted-foreground">Welcome back! Here's what's happening with your store.</p>
      </div>

      {/* Stats Grid */}
      <div className="grid gap-6 md:grid-cols-2 lg:grid-cols-4 mb-8">
        {statCards.map((stat, index) => (
          <Card key={index}>
            <CardContent className="p-6">
              {isLoading ? (
                <div className="space-y-3">
                  <Skeleton className="h-4 w-24" />
                  <Skeleton className="h-8 w-32" />
                  <Skeleton className="h-4 w-20" />
                </div>
              ) : (
                <>
                  <div className="flex items-center justify-between mb-4">
                    <span className="text-sm text-muted-foreground">{stat.title}</span>
                    <div className={`h-10 w-10 rounded-lg ${stat.bgColor} flex items-center justify-center`}>
                      <stat.icon className={`h-5 w-5 ${stat.color}`} />
                    </div>
                  </div>
                  <p className="text-3xl font-bold mb-1">{stat.value}</p>
                  <div className="flex items-center text-sm">
                    {stat.change > 0 ? (
                      <>
                        <TrendingUp className="h-4 w-4 text-success mr-1" />
                        <span className="text-success">+{stat.change}%</span>
                      </>
                    ) : stat.change < 0 ? (
                      <>
                        <TrendingDown className="h-4 w-4 text-destructive mr-1" />
                        <span className="text-destructive">{stat.change}%</span>
                      </>
                    ) : (
                      <span className="text-muted-foreground">No change</span>
                    )}
                    <span className="text-muted-foreground ml-1">vs last month</span>
                  </div>
                </>
              )}
            </CardContent>
          </Card>
        ))}
      </div>

      {/* Recent Orders & Quick Actions */}
      <div className="grid gap-6 lg:grid-cols-2">
        {/* Recent Orders */}
        <Card>
          <CardHeader className="flex flex-row items-center justify-between">
            <CardTitle>Recent Orders</CardTitle>
            <Button variant="ghost" size="sm" asChild>
              <Link href="/admin/orders">
                View All <ArrowRight className="h-4 w-4 ml-1" />
              </Link>
            </Button>
          </CardHeader>
          <CardContent>
            <div className="space-y-4">
              {[
                { id: "ORD-2024-0005", customer: "Emily Davis", amount: 384.75, status: "Pending" },
                { id: "ORD-2024-0004", customer: "Sarah Williams", amount: 2157.84, status: "Processing" },
                { id: "ORD-2024-0003", customer: "Mike Johnson", amount: 970.92, status: "Shipped" },
                { id: "ORD-2024-0002", customer: "Jane Smith", amount: 483.84, status: "Delivered" },
                { id: "ORD-2024-0001", customer: "John Doe", amount: 1671.84, status: "Delivered" },
              ].map((order) => (
                <div key={order.id} className="flex items-center justify-between py-2 border-b last:border-0">
                  <div>
                    <p className="font-medium">{order.id}</p>
                    <p className="text-sm text-muted-foreground">{order.customer}</p>
                  </div>
                  <div className="text-right">
                    <p className="font-medium">${order.amount.toFixed(2)}</p>
                    <span
                      className={`text-xs px-2 py-0.5 rounded-full ${
                        order.status === "Delivered"
                          ? "bg-success/10 text-success"
                          : order.status === "Shipped"
                            ? "bg-chart-2/10 text-chart-2"
                            : order.status === "Processing"
                              ? "bg-primary/10 text-primary"
                              : "bg-warning/10 text-warning"
                      }`}
                    >
                      {order.status}
                    </span>
                  </div>
                </div>
              ))}
            </div>
          </CardContent>
        </Card>

        {/* Quick Actions */}
        <Card>
          <CardHeader>
            <CardTitle>Quick Actions</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="grid grid-cols-2 gap-4">
              <Button variant="outline" className="h-24 flex-col bg-transparent" asChild>
                <Link href="/admin/products/new">
                  <Package className="h-6 w-6 mb-2" />
                  Add Product
                </Link>
              </Button>
              <Button variant="outline" className="h-24 flex-col bg-transparent" asChild>
                <Link href="/admin/orders">
                  <ShoppingCart className="h-6 w-6 mb-2" />
                  View Orders
                </Link>
              </Button>
              <Button variant="outline" className="h-24 flex-col bg-transparent" asChild>
                <Link href="/admin/customers">
                  <Users className="h-6 w-6 mb-2" />
                  Manage Customers
                </Link>
              </Button>
              <Button variant="outline" className="h-24 flex-col bg-transparent" asChild>
                <Link href="/admin/categories">
                  <Tag className="h-6 w-6 mb-2" />
                  Categories
                </Link>
              </Button>
            </div>
          </CardContent>
        </Card>
      </div>
    </div>
  )
}
